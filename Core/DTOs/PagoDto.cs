namespace Contabilidad.Core.DTOs
{
    public class PagoDto
    {
        public int Codigo { get; set; }
        public int FacturaCodigo { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal MontoPagado { get; set; }
    }

}
