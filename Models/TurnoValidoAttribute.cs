namespace JonaPark.Models;
using System.ComponentModel.DataAnnotations;

public class TurnoValidoAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var turno = value as string;

        if (string.IsNullOrWhiteSpace(turno))
            return new ValidationResult("El turno es obligatorio.");

        if (turno != "Mañana" && turno != "Tarde")
            return new ValidationResult("Turno no válido. Debe ser 'Mañana' o 'Tarde'.");

        return ValidationResult.Success;
    }
}