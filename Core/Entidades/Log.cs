namespace Contabilidad.Core.Entidades
{
    public class Log
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Mensaje { get; set; }
        public string? Detalle { get; set; }
    }
}
