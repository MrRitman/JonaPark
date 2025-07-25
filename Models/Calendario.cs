namespace JonaPark.Models
{
    public class Calendario
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } // Día completo (día/mes/año)
        public string Turno { get; set; }   // "Mañana" o "Tarde"
    }
}
