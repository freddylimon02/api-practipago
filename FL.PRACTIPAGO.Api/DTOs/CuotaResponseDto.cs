namespace FL.PRACTIPAGO.Api.DTOs
{
    public class CuotaResponseDto
    {
        public int IdCuota { get; set; }
        public int NumeroCuota { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public bool Pagada { get; set; }
        public DateTime? FechaPago { get; set; }
        public decimal? MontoMulta { get; set; }
        public decimal SaldoPendiente { get; set; }
    }
}
