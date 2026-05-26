namespace FL.PRACTIPAGO.Api.DTOs
{
    public class ClienteResponseDto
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
        public List<ContratoResponseDto> Contratos { get; set; }

      
    }
}
