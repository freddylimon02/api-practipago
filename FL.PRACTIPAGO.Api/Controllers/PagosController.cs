using FL.PRACTIPAGO.Api.Attributes;
using FL.PRACTIPAGO.Api.DTOs;
using FL.PRACTIPAGO.Api.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace FL.PRACTIPAGO.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    
    public class PagosController : Controller
    {
        private readonly PagoService _pagoService;
        private readonly ILogger<PagosController> _logger;
        public PagosController(PagoService pagoService, ILogger<PagosController> logger)
        {
            _pagoService = pagoService;
            _logger = logger;
        }

        [HttpGet("cliente/{IdServicio}/{tipoDoc}/{dni}")]
        [Authorize]
        [ProducesResponseType(typeof(ClienteResponseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClienteResponseDto>> ConsultarPorDni(int IdServicio, string tipoDoc,string dni )
        {
            try
            {
                var resultado = await _pagoService.ConsultarPorDniAsync(IdServicio, tipoDoc, dni);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en ConsultarPorDni");
                //return StatusCode(500, new { mensaje = "Error interno del servidor" });
                return StatusCode(500, new
                {
                    mensaje = ex.Message,
                    detalle = ex.InnerException?.Message
                });
            }
        }
        /// <summary>
        /// Consulta los datos de un contrato específico por DNI y número de contrato
        /// </summary>
        /// <param name="dni">Número de DNI del cliente</param>
        /// <param name="numeroContrato">Número de contrato</param>
        /// <returns>Información del contrato y sus cuotas</returns>
        [HttpGet("cliente/{dni}/contrato/{numeroContrato}")]
        [ProducesResponseType(typeof(ContratoResponseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ContratoResponseDto>> ConsultarPorDniYContrato(
            string dni,
            string numeroContrato)
        {
            try
            {
                var resultado = await _pagoService.ConsultarPorDniYContratoAsync(dni, numeroContrato);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en ConsultarPorDniYContrato");
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }
    }
}
