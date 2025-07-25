using JonaPark.Data;
using JonaPark.Models;
using JonaPark.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace JonaPark.Controllers
{
    public class ReservaController : Controller
    {
        private readonly JonaParkContext _context;
        private readonly EmailService _emailService;

        public ReservaController(JonaParkContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult Calendario()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ComprobarDisponibilidad(DateTime fecha, string turno)
        {
            var existe = await _context.Reservas.AnyAsync(r => r.Fecha == fecha && r.Turno == turno);
            return Json(!existe); // true = disponible
        }

        [HttpPost]
        public IActionResult Formulario(DateTime fecha, string turno)
        {
            var hoy = DateTime.Today;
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

            return RedirectToAction("FormularioReserva", new { fecha = fecha.ToString("yyyy-MM-dd"), turno });
        }

        [HttpGet]
        public IActionResult FormularioReserva(string fecha, string turno)
        {
            var reserva = new Reserva
            {
                Fecha = DateTime.Parse(fecha),
                Turno = turno,
                Cliente = new Cliente() // importante para evitar null reference
            };

            return View("Formulario", reserva);
        }

        [HttpPost]
        public IActionResult PreConfirmarReserva(Reserva reserva)
        {
            if (!ModelState.IsValid || reserva.Cliente == null || !DniValido(reserva.Cliente.Dni))
            {
                if (reserva.Cliente == null || !DniValido(reserva.Cliente.Dni))
                {
                    ModelState.AddModelError("Cliente.Dni", "El DNI no es válido.");
                }

                return View("Formulario", reserva);
            }

            // Se muestra la vista de confirmación sin guardar nada aún
            return View("Confirmacion", reserva);
        }


        [HttpPost]
        public async Task<IActionResult> ConfirmarReserva(Reserva reserva)
        {
            if (!ModelState.IsValid)
                return View("Formulario", reserva);

            // Validación personalizada ya está en IValidatableObject

            // Si no existe el cliente, lo añadimos
            var clienteExistente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Dni == reserva.Cliente.Dni);

            if (clienteExistente == null)
            {
                _context.Clientes.Add(reserva.Cliente);
                await _context.SaveChangesAsync();
                reserva.ClienteId = reserva.Cliente.Id;
            }
            else
            {
                reserva.ClienteId = clienteExistente.Id;
                reserva.Cliente = clienteExistente;
            }

            // Añadimos la reserva
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            // Enviar correo
            string asunto = "Confirmación de Reserva - JonaPark";
            string mensaje = $@"
            <h3>¡Gracias por tu reserva, {reserva.Cliente.Nombre}!</h3>
            <p>Has reservado el día <strong>{reserva.Fecha:dd/MM/yyyy}</strong> en el turno <strong>{reserva.Turno}</strong>.</p>
            <p>Para confirmar tu plaza, debes realizar una paga y señal. Nos pondremos en contacto contigo pronto.</p>
            <p>Si tienes cualquier duda, contáctanos respondiendo a este correo.</p>
            <br />
            <p>— El equipo de JonaPark</p>";

            await _emailService.EnviarCorreoReservaAsync(reserva.Cliente.Email, asunto, mensaje);

            return RedirectToAction("Gracias");
        }


        public IActionResult Gracias()
        {
            return View();
        }

        private bool DniValido(string dni)
        {
            dni = dni?.ToUpper();
            if (string.IsNullOrWhiteSpace(dni) || !Regex.IsMatch(dni, @"^\d{8}[A-HJ-NP-TV-Z]$")) return false;

            string letras = "TRWAGMYFPDXBNJZSQVHLCKE";
            int numero = int.Parse(dni.Substring(0, 8));
            char letraEsperada = letras[numero % 23];
            return dni[8] == letraEsperada;
        }
    }


}
