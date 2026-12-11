using System.Text.RegularExpressions;

namespace JonaPark.Models
{
    /// <summary>
    /// Validación única de DNI y NIE (8 dígitos + letra, o X/Y/Z + 7 dígitos + letra).
    /// </summary>
    public static class DocumentoIdentidad
    {
        private const string Letras = "TRWAGMYFPDXBNJZSQVHLCKE";
        private static readonly Regex Formato = new(@"^([0-9]{8}|[XYZ][0-9]{7})[A-Z]$", RegexOptions.Compiled);

        /// <summary>Mayúsculas, sin espacios ni guiones.</summary>
        public static string Normalizar(string? documento) =>
            (documento ?? string.Empty).Trim().ToUpperInvariant().Replace(" ", "").Replace("-", "");

        public static bool EsValido(string? documento)
        {
            var d = Normalizar(documento);
            if (!Formato.IsMatch(d)) return false;

            // En el NIE, X/Y/Z se sustituyen por 0/1/2 antes de calcular la letra
            var cuerpo = d[0] switch
            {
                'X' => "0" + d[1..8],
                'Y' => "1" + d[1..8],
                'Z' => "2" + d[1..8],
                _ => d[..8]
            };

            return Letras[int.Parse(cuerpo) % 23] == d[8];
        }
    }
}