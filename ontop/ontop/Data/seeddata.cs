using ontop.Models;

namespace ontop.Data
{
    public class seeddata
    {
        public static List<Category> Categories = new List<Category>
        {
            new Category {CategoryId = 1, CategoryName = "Electric", CategoryDescription = "Hang dien tu"},
            new Category {CategoryId = 2, CategoryName= "Book", CategoryDescription = "Sach"}
        };

        public static List<Product> Products = new List<Product>
        {
            new Product {ProductId = 1, ProductName = "Laptop", ProductDescription = "May tinh sach tay", ProductPrice =5000, CategoryId = 1},
            new Product {ProductId = 2, ProductName = "TV", ProductDescription = "Ti vi", ProductPrice =5000, CategoryId = 1},
            new Product {ProductId = 3, ProductName = "StoryBook", ProductDescription = "Truyen", ProductPrice =5000, CategoryId = 2},
            new Product {ProductId = 4, ProductName = "TextBook", ProductDescription = "Sach giao khoa", ProductPrice =5000, CategoryId = 2}
        };
    }
}
