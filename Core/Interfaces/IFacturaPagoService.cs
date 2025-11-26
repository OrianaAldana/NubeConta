using Contabilidad.Core.DTOs;

namespace Contabilidad.Core.Interfaces
{
    public interface IFacturaPagoService
    {
        Task<ReporteClienteDto> ObtenerReporteCliente(int clienteId);
    }
}
