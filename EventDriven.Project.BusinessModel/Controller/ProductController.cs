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



        public List<ProductDetailModel> GetAllProducts()
        {
            return productRepository.GetAll();
        }
    }
}
