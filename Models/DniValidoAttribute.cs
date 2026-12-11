namespace JonaPark.Models;
using System.ComponentModel.DataAnnotations;

public class DniValidoAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var documento = value as string;

        if (string.IsNullOrWhiteSpace(documento))
            return new ValidationResult("El DNI/NIE es obligatorio.");

        if (!DocumentoIdentidad.EsValido(documento))
            return new ValidationResult("El DNI/NIE no es válido.");

        return ValidationResult.Success;
    }
}