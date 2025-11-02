using System.Collections.Generic;
using HotelReservationSystem.Domain.Model.Service.Shared;
using HotelReservationSystem.Data.Repositories.Service;

namespace HotelReservationSystem.Presenter.Controller
{
    public class OrderProductController
    {
        private readonly OrderProductRepository _repository;

        public OrderProductController()
        {
            _repository = new OrderProductRepository();
        }
        public void AddOrder(OrderProduct order)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.ItemName))
                return;

            _repository.AddOrUpdate(order);
        }
        public List<OrderProduct> GetOrders()
        {
            return _repository.GetAll();
        }
        public void RemoveOrder(string itemName)
        {
            if (!string.IsNullOrWhiteSpace(itemName))
                _repository.Delete(itemName);
        }
        public void ClearAllOrders()
        {
            _repository.ClearAll();
        }
    }
}
