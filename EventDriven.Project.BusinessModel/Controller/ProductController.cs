using EventDriven.Project.BusinessModel.Repository;
using EventDriven.Project.Model;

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

        public void Delete(int productId)
        {
            if (productId <= 0) throw new Exception("Invalid product Id");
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
    }
}
