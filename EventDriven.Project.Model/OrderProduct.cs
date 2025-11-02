using System.ComponentModel.DataAnnotations;

namespace HotelReservationSystem.Domain.Model.Service.Shared
{
    public class OrderProduct
    {
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice => Quantity * Price;
    }
}