using System.Data;
using EventDriven.Project.BusinessModel.Repository;
using EventDriven.Project.Model;

namespace EventDriven.Project.BusinessModel.Controller
{
    public class ProductController
    {
        private ProductRepository productRepository;

        public ProductController()
        {
            productRepository = new ProductRepository();
        }

        
        public void AddProduct(ProductDetailModel product)
        {
            productRepository.AddProductReturnId(product); 
        }

        
        public int AddProductReturnId(ProductDetailModel product)
        {
            return productRepository.AddProductReturnId(product);
        }

        public DataTable GetTop50Products()
        {
            return productRepository.GetTop50Products();
        }
    }
}
