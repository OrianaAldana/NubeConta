using Contabilidad.Core.DTOs;
using Contabilidad.Core.Interfaces;

namespace Contabilidad.Infraestructura.Repositorio
{
    public class FacturaPagoService : IFacturaPagoService
    {
        private readonly HttpClient _http;

        public FacturaPagoService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ReporteClienteDto> ObtenerReporteCliente(int clienteId)
        {
            var reporte = new ReporteClienteDto();
            reporte.ClienteId = clienteId;

            List<FacturaDto>? facturas = null;
            List<PagoDto>? pagos = null;

            try
            {
                facturas = await _http.GetFromJsonAsync<List<FacturaDto>>(
                    "https://programacionweb2examen3-production.up.railway.app/api/Facturas/Listar"
                );
            }
            catch (Exception ex)
            {
                reporte.Error = "Error obteniendo facturas: " + ex.Message;
            }

            try
            {
                pagos = await _http.GetFromJsonAsync<List<PagoDto>>(
                    "https://programacionweb2examen3-production.up.railway.app/api/Pagos/Listar"
                );
            }
            catch (Exception ex)
            {
                reporte.Error += " | Error obteniendo pagos: " + ex.Message;
            }

            facturas ??= new List<FacturaDto>();
            pagos ??= new List<PagoDto>();

            // Filtrar por cliente
            var facturasCliente = facturas.Where(f => f.ClienteCi == clienteId).ToList();
            var pagosCliente = pagos.Where(p => facturasCliente.Any(f => f.Codigo == p.FacturaCodigo)).ToList();

            // Cálculos
            reporte.Facturas = facturasCliente;
            reporte.Pagos = pagosCliente;

            reporte.TotalFacturado = facturasCliente.Sum(f => f.MontoTotal);
            reporte.TotalPagado = pagosCliente.Sum(p => p.MontoPagado);
            reporte.DeudaActual = reporte.TotalFacturado - reporte.TotalPagado;

            return reporte;
        }
    }
}
