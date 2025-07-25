namespace JonaPark.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public class DniValidoAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var dni = value as string;

        if (string.IsNullOrWhiteSpace(dni))
            return new ValidationResult("El DNI es obligatorio.");

        dni = dni.ToUpper().Trim();

        if (!Regex.IsMatch(dni, @"^\d{8}[A-Z]$"))
            return new ValidationResult("El DNI debe tener 8 números y una letra.");

        string letras = "TRWAGMYFPDXBNJZSQVHLCKE";
        int numero = int.Parse(dni.Substring(0, 8));
        char letraEsperada = letras[numero % 23];

        if (dni[8] != letraEsperada)
            return new ValidationResult("La letra del DNI no es válida.");

        return ValidationResult.Success;
    }
}

