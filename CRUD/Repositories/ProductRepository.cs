using CRUD.Models;

namespace CRUD.Repositories
{
    public class ProductRepository : IProductRepostory
    {
        private static List<Product> products = new();
        private static int nextId = 1;

        public void Add(Product product)
        {
            product.Id = nextId++;
            products.Add(product);
        }

        public void Delete(int id)
        {
            var selectProduct = GetById(id);

            if (selectProduct != null)
            {
                products.Remove(selectProduct);
            }
        }

        public List<Product> GetAll()
        {
            return products;
        }

        public Product? GetById(int id)
        {
            return products.Where(p => p.Id == id).FirstOrDefault();
        }

        public void Update(Product product)
        {
            var selectProdut = GetById(product.Id);

            if (selectProdut != null)
            {
                selectProdut.Price = product.Price;
                selectProdut.Name = product.Name;
                selectProdut.Description = product.Description;
            }
        }
    }
}
