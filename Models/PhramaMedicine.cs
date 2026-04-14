using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ABCPharma.Models
{
    public class PhramaMedicine
    {       
        public required string MedicineName { get; set; }
        public required string Notes { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public required string Brand { get; set; }
    }
}
