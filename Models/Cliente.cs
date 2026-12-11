using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace JonaPark.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required]
        [DniValido]
        [Display(Name = "DNI / NIE")]
        public string Dni { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Debe ser un correo válido")]
        [StringLength(255, ErrorMessage = "Máximo 255 caracteres")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^[67]\d{8}$", ErrorMessage = "Debe comenzar por 6 o 7 y tener 9 dígitos")]
        public string Telefono { get; set; }

        // Suscripción a novedades
        [Required]
        public bool Info { get; set; }

        // Relación 1:N (un cliente, muchas reservas)
        [ValidateNever]
        public List<Reserva> Reservas { get; set; } = new();

        public Cliente()
        {
        }

        public Cliente(string nombre, string email, string telefono)
        {
            Nombre = nombre;
            Email = email;
            Telefono = telefono;
        }

        public Cliente(int id, string dni, string nombre, string apellido, string email, string telefono, bool info)
        {
            Id = id;
            Dni = dni;
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            Telefono = telefono;
            Info = info;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Cliente otroCliente)
            {
                return this.Id == otroCliente.Id;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}