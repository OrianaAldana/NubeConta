namespace Contabilidad.Core.Entidades
{
    public class Pago
    {
        public int Codigo { get; set; }
        public int FacturaCodigo { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal MontoPagado { get; set; }
    }
}
