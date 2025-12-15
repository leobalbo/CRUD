using CRUD.Models;
using CRUD.Repositories;

namespace CRUD.Services
{
    public class ProductService
    {
        private readonly IProductRepostory repostory;

        public ProductService(IProductRepostory repostory)
        {
            this.repostory = repostory;
        }

        public List<Product> GetAll() => repostory.GetAll();
        public Product? GetById(int id) => repostory.GetById(id);
        public void Create(Product product) => repostory.Add(product);
        public void Update(Product product) => repostory.Update(product);
        public void Delete(int id) => repostory.Delete(id);
    }
}
