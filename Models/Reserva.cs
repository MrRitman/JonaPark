using System.ComponentModel.DataAnnotations;

namespace JonaPark.Models
{
    public class Reserva : IValidatableObject
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public int ClienteId { get; set; }


        [Required]
        [FechaFinDeSemanaValida]
        public DateTime Fecha { get; set; }

        [Required]
        [TurnoValido]
        public string Turno { get; set; } // "Mañana" o "Tarde"

        //Constructores
        public Reserva()
        {
        }

        public Reserva(int id, Cliente cliente, int clienteId, DateTime fecha, string turno)
        {
            Id = id;
            Cliente = cliente;
            ClienteId = clienteId;
            Fecha = fecha;
            Turno = turno;
        }

        public Reserva(Cliente cliente, DateTime fecha, string turno)
        {
            Cliente = cliente;
            Fecha = fecha;
            Turno = turno;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Reserva otraReserva)
            {
                return this.Id == otraReserva.Id;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var hoy = DateTime.Today;

            if (Fecha <= hoy)
            {
                yield return new ValidationResult("La fecha debe ser posterior al día de hoy.", new[] { nameof(Fecha) });
            }

            if (Fecha.DayOfWeek != DayOfWeek.Saturday && Fecha.DayOfWeek != DayOfWeek.Sunday)
            {
                yield return new ValidationResult("Solo se permiten reservas en sábado o domingo.", new[] { nameof(Fecha) });
            }

            if (string.IsNullOrWhiteSpace(Turno) ||
                !(Turno.ToLower() == "mañana" || Turno.ToLower() == "tarde"))
            {
                yield return new ValidationResult("El turno debe ser 'Mañana' o 'Tarde'.", new[] { nameof(Turno) });
            }
        }
    }
}

