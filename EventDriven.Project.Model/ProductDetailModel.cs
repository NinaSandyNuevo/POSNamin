namespace EventDriven.Project.Model
{
    public class ProductDetailModel
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string Supplier { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
    }
}