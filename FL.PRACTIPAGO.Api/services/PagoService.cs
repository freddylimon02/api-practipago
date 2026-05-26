using FL.PRACTIPAGO.Api.DTOs;
using FL.PRACTIPAGO.Api.Repositories;

namespace FL.PRACTIPAGO.Api.services
{
    public class PagoService
    {
        private readonly PagoRepository _repository;
        private readonly ILogger<PagoService> _logger;

        public PagoService(PagoRepository repository, ILogger<PagoService> logger)
        {
            _repository = repository;
            _logger = logger;
        }
        public async Task<ClienteResponseDto> ConsultarPorDniAsync(int IdServicio, string tipoDoc, string dni)
        {
            try
            {
                var cliente = await _repository.ObtenerClientePorDniAsync(IdServicio, tipoDoc, dni );
                if (cliente == null)
                    throw new KeyNotFoundException($"No se encontró cliente con DNI:  {IdServicio} {tipoDoc}  {dni}");

                return cliente;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar cliente por DNI: {Dni}", dni);
                throw;
            }
        }
        public async Task<ContratoResponseDto> ConsultarPorDniYContratoAsync(string dni, string numeroContrato)
        {
            try
            {
                var contrato = await _repository.ObtenerContratoPorDniYNumeroAsync(dni, numeroContrato);
                if (contrato == null)
                    throw new KeyNotFoundException($"No se encontró contrato {numeroContrato} para el DNI: {dni}");

                return contrato;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar contrato: {NumeroContrato} para DNI: {Dni}", numeroContrato, dni);
                throw;
            }
        }
    }
}
