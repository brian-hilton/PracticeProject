namespace PracticeProject.Models
{
    public class Order(string CustomerName, decimal Amount)
    {
        public string CustomerName { get; set; } = CustomerName;
        public decimal Amount { get; set; } = Amount;
    }
}
