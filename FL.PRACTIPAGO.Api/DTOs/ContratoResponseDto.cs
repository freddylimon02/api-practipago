namespace FL.PRACTIPAGO.Api.DTOs
{

    // DTOs/ContratoResponseDto.cs
    public class ContratoResponseDto
    {
        public string NumeroContrato { get; set; }
        public decimal PrecioLote { get; set; }
        public int CuotasPagadas { get; set; }
        public int CuotasPendientes { get; set; }
        public decimal TotalDeuda { get; set; }
        public decimal TotalMultas { get; set; }
        public List<CuotaResponseDto> Cuotas { get; set; }
    }

}
