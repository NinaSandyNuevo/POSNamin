using System;
using System.Data;
using EventDriven.Project.BusinessModel.Repository;

namespace EventDriven.Project.BusinessModel.Controller
{
    public class StockController
    {
        private readonly StockRepository repo = new StockRepository();

        public DataTable LoadStockData()
        {
            return repo.GetTopProducts();
        }

        public int GetTotalInventory()
        {
            return repo.GetTotalInventory();
        }

        public int GetLowStockCount()
        {
            return repo.GetLowStockCount();
        }

        public DataTable GetSalesByDate(DateTime salesDate)
        {
            return repo.GetSalesByDate(salesDate);
        }

        public decimal GetTotalSalesByDate(DateTime salesDate)
        {
            return repo.GetTotalSalesByDate(salesDate);
        }
    }
}
