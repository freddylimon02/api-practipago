using FL.PRACTIPAGO.Api.Data;
using FL.PRACTIPAGO.Api.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using System.Xml.Linq;

namespace FL.PRACTIPAGO.Api.Repositories
{
    public class PagoRepository
    {
        private readonly ApplicationDbContext _context;

        public PagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        // SP: USP_OBTENER_CLIENTE_POR_DNI
        public async Task<ClienteResponseDto> ObtenerClientePorDniAsync(int IdService, string tipoDoc, string dni)
        {
            var parameterIdService = new SqlParameter("@idService", IdService);
            var parameterDocumentType = new SqlParameter("@documentType", tipoDoc);
            var parameterDocument = new SqlParameter("@document", dni);


            var resultado = await _context.Set<ClienteResult>()
                .FromSqlRaw("EXEC proc_PractiPago_Consulta @idService, @documentType, @document", parameterIdService,parameterDocumentType,parameterDocument)
                .ToListAsync();

            if (!resultado.Any())
                return null;

            // Mapear el resultado del SP a tu DTO
            var cliente = new ClienteResponseDto
            {
                responseCode = resultado.First().responseCode,
                responseDescription = resultado.First().responseDescription,
                customerName= resultado.First().customerName,
                concept = resultado.First().concept,
                quota = resultado.First().quota,
                currency = resultado.First().currency,
                amountDue = resultado.First().amountDue,
                amount = resultado.First().amount,
                dueDate = resultado.First().dueDate,
                paymentReference = resultado.First().paymentReference,

                Contratos = new List<ContratoResponseDto>()
            };

            // Obtener contratos del cliente
            //var contratos = await ObtenerContratosPorClienteAsync(cliente.Dni);
            //cliente.Contratos = contratos;

            return cliente;
        }
        // SP: USP_OBTENER_CONTRATO_POR_DNI_Y_NUMERO
        public async Task<ContratoResponseDto> ObtenerContratoPorDniYNumeroAsync(string dni, string numeroContrato)
        {
            var parameters = new[]
            {
            new SqlParameter("@Dni", dni),
            new SqlParameter("@NumeroContrato", numeroContrato)
        };

            var resultado = await _context.Set<ContratoResult>()
                .FromSqlRaw("EXEC USP_OBTENER_CONTRATO_POR_DNI_Y_NUMERO @Dni, @NumeroContrato", parameters)
                .ToListAsync();

            if (!resultado.Any())
                return null;

            var contrato = new ContratoResponseDto
            {
                NumeroContrato = resultado.First().NumeroContrato,
                PrecioLote = resultado.First().PrecioLote,
                CuotasPagadas = resultado.First().CuotasPagadas,
                CuotasPendientes = resultado.First().CuotasPendientes,
                TotalDeuda = resultado.First().TotalDeuda,
                TotalMultas = resultado.First().TotalMultas,
                Cuotas = new List<CuotaResponseDto>()
            };

            // Obtener cuotas del contrato
            //var cuotas = await ObtenerCuotasPorContratoAsync(numeroContrato);
            //contrato.Cuotas = cuotas;

            return contrato;
        }

        public class ClienteResult
        {

            public string responseCode { get; set; }
            public string responseDescription { get; set; }
            public string customerName { get; set; }
            public string concept { get; set; }
            public int quota { get; set; }
            public string currency { get; set; }
            public decimal amountDue { get; set; }
            public decimal amount { get; set; }
            public DateTime dueDate { get; set; }
            public string paymentReference { get; set; }
        }
        public class ContratoResult
        {
            public string NumeroContrato { get; set; }
            public decimal PrecioLote { get; set; }
            public int CuotasPagadas { get; set; }
            public int CuotasPendientes { get; set; }
            public decimal TotalDeuda { get; set; }
            public decimal TotalMultas { get; set; }
        }
    }
}
