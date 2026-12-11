namespace JonaPark.Models;
using System;
using System.ComponentModel.DataAnnotations;

public class FechaFinDeSemanaValidaAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateOnly fecha)
            return new ValidationResult("Fecha inválida.");

        var hoy = DateOnly.FromDateTime(DateTime.Today);

        if (fecha <= hoy)
            return new ValidationResult("La fecha debe ser posterior al día de hoy.");

        if (fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday)
            return new ValidationResult("Solo se permiten reservas en sábado o domingo.");

        return ValidationResult.Success;
    }
}