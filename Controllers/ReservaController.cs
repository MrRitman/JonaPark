using JonaPark.Data;
using JonaPark.Models;
using JonaPark.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net;

namespace JonaPark.Controllers
{
    public class ReservaController : Controller
    {
        private readonly JonaParkContext _context;
        private readonly EmailService _emailService;
        private readonly ILogger<ReservaController> _logger;

        public ReservaController(JonaParkContext context, EmailService emailService, ILogger<ReservaController> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public IActionResult Calendario()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ComprobarDisponibilidad(DateOnly fecha, string turno)
        {
            var existe = await _context.Reservas
                .AnyAsync(r => r.Fecha == fecha && r.Turno == turno && r.Estado != EstadoReserva.Cancelada);
            return Json(!existe); // true = disponible
        }

        [HttpPost]
        public async Task<IActionResult> Formulario(DateOnly fecha, string turno)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            if (fecha < hoy)
            {
                TempData["Error"] = "No puedes seleccionar una fecha pasada.";
                return RedirectToAction("Calendario");
            }

            var diaSemana = fecha.DayOfWeek;
            bool esValido = false;

            if (diaSemana >= DayOfWeek.Monday && diaSemana <= DayOfWeek.Friday)
            {
                esValido = turno == "Tarde";
            }
            else if (diaSemana == DayOfWeek.Saturday || diaSemana == DayOfWeek.Sunday)
            {
                esValido = turno == "Mañana" || turno == "Tarde";
            }

            if (!esValido)
            {
                TempData["Error"] = "Turno no válido para el día seleccionado.";
                return RedirectToAction("Calendario");
            }

            // Comprobamos disponibilidad antes de dejar rellenar el formulario
            var ocupado = await _context.Reservas
                .AnyAsync(r => r.Fecha == fecha && r.Turno == turno && r.Estado != EstadoReserva.Cancelada);
            if (ocupado)
            {
                TempData["Error"] = "Ese día y turno ya están reservados.";
                return RedirectToAction("Calendario");
            }

            return RedirectToAction("FormularioReserva", new { fecha = fecha.ToString("yyyy-MM-dd"), turno });
        }

        [HttpGet]
        public IActionResult FormularioReserva(string fecha, string turno)
        {
            if (!DateOnly.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaReserva))
            {
                TempData["Error"] = "Fecha no válida.";
                return RedirectToAction("Calendario");
            }

            var reserva = new Reserva
            {
                Fecha = fechaReserva,
                Turno = turno,
                Cliente = new Cliente() // importante para evitar null reference
            };

            return View("Formulario", reserva);
        }

        [HttpPost]
        [EnableRateLimiting("reservas")]
        public IActionResult PreConfirmarReserva(Reserva reserva)
        {
            if (reserva.Cliente != null)
                reserva.Cliente.Dni = DocumentoIdentidad.Normalizar(reserva.Cliente.Dni);

            // La validación del DNI/NIE ya la hace el atributo [DniValido] en ModelState
            if (!ModelState.IsValid || reserva.Cliente == null)
            {
                return View("Formulario", reserva);
            }

            // Se muestra la vista de confirmación sin guardar nada aún
            return View("Confirmacion", reserva);
        }

        [HttpPost]
        [EnableRateLimiting("reservas")]
        public async Task<IActionResult> ConfirmarReserva(Reserva reserva)
        {
            // Normalizamos antes de buscar/guardar para que el índice único funcione
            if (reserva.Cliente != null)
            {
                reserva.Cliente.Dni = DocumentoIdentidad.Normalizar(reserva.Cliente.Dni);
            }

            if (!ModelState.IsValid || reserva.Cliente == null)
                return View("Formulario", reserva);

            // Disponibilidad: se vuelve a comprobar justo antes de guardar
            var ocupado = await _context.Reservas
                .AnyAsync(r => r.Fecha == reserva.Fecha && r.Turno == reserva.Turno && r.Estado != EstadoReserva.Cancelada);
            if (ocupado)
            {
                TempData["Error"] = "Lo sentimos, ese día y turno ya han sido reservados.";
                return RedirectToAction("Calendario");
            }

            // Cliente: si ya existe (por DNI/NIE) se reutiliza; si no, se inserta junto con la reserva
            var clienteExistente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Dni == reserva.Cliente.Dni);

            if (clienteExistente != null)
            {
                reserva.Cliente = clienteExistente;
                reserva.ClienteId = clienteExistente.Id;
            }

            reserva.Estado = EstadoReserva.Pendiente;
            reserva.CreadaEn = DateTime.UtcNow;

            // Un único SaveChanges (una sola transacción): o se guardan cliente y reserva, o nada.
            // Si dos personas llegan a la vez, el índice único (Fecha, Turno) de la BBDD hace que solo una se guarde.
            _context.Reservas.Add(reserva);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "No se pudo guardar la reserva {Fecha} {Turno}", reserva.Fecha, reserva.Turno);
                TempData["Error"] = "No se pudo completar la reserva. Es posible que ese día y turno acaben de ser reservados; inténtalo de nuevo.";
                return RedirectToAction("Calendario");
            }

            // Enviar correo. Si falla, la reserva ya está guardada: no mostramos error al usuario.
            string asunto = "Confirmación de Reserva - JonaPark";
            string mensaje = $@"
            <h3>¡Gracias por tu reserva, {WebUtility.HtmlEncode(reserva.Cliente.Nombre)}!</h3>
            <p>Has reservado el día <strong>{reserva.Fecha:dd/MM/yyyy}</strong> en el turno <strong>{reserva.Turno}</strong>.</p>
            <p>Para confirmar tu plaza, debes realizar una paga y señal. Nos pondremos en contacto contigo pronto.</p>
            <p>Si tienes cualquier duda, contáctanos respondiendo a este correo.</p>
            <br />
            <p>— El equipo de JonaPark</p>";

            try
            {
                await _emailService.EnviarCorreoReservaAsync(reserva.Cliente.Email, asunto, mensaje);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "No se pudo enviar el correo de la reserva {Id}", reserva.Id);
            }

            return RedirectToAction("Gracias");
        }

        public IActionResult Gracias()
        {
            return View();
        }
    }
}