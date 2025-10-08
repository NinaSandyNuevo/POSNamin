using EventDriven.Project.BusinessModel.Repository;
using EventDriven.Project.Model;
using System;
using System.Collections.Generic;

namespace EventDriven.Project.BusinessModel.Controller
{
    public class ProductController
    {
        private readonly ProductRepository productRepository;

        public ProductController()
        {
            productRepository = new ProductRepository();
        }

        public void Add(ProductDetailModel model)
        {
            if (model == null) throw new Exception("Missing parameter: model");
            productRepository.AddProduct(model);
        }

        public void Update(ProductDetailModel model)
        {
            if (model == null) throw new Exception("Missing parameter: model");
            productRepository.UpdateProduct(model);
        }

        public void Delete(string productId)
        {
            if (string.IsNullOrEmpty(productId)) throw new Exception("Invalid product Id");
            productRepository.DeleteProduct(productId);
        }

        public List<ProductDetailModel> GetAllProducts()
        {
            return productRepository.GetAll();
        }

        public int GetTotalInventory()
        {
            return productRepository.GetTotalInventory();
        }

        public List<ProductDetailModel> GetLowStockProducts(int threshold = 10)
        {
            return productRepository.GetLowStockProducts(threshold);
        }
        public List<ProductDetailModel> SearchProducts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return productRepository.GetAll();

            return productRepository.SearchProducts(keyword);
        }

    }
}
