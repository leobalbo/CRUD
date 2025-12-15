using CRUD.Models;

namespace CRUD.Repositories
{
    public interface IProductRepostory
    {
        List<Product> GetAll();
        Product? GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int product);

    }
}
