using Contabilidad.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Contabilidad.Presentacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IFacturaPagoService _service;

        public ReportController(IFacturaPagoService service)
        {
            _service = service;
        }

        [HttpGet("{clienteId}")]
        public async Task<IActionResult> Get(int clienteId)
        {
            var result = await _service.ObtenerReporteCliente(clienteId);

            if (!string.IsNullOrEmpty(result.Error))
                return StatusCode(207, result); // 207: Multi-Status

            return Ok(result);
        }
    }
}
