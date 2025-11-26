namespace Contabilidad.Core.DTOs
{
    public class ReporteClienteDto
    {
        public int ClienteId { get; set; }
        public decimal TotalFacturado { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal DeudaActual { get; set; }

        public List<FacturaDto> Facturas { get; set; }
        public List<PagoDto> Pagos { get; set; }
        public string Error { get; set; }    // si algún servicio falla
    }

}
