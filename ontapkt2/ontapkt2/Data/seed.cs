using ontapkt2.Models;

namespace ontapkt2.Data
{
    public class seed
    {
        public static List<Category> Categories = new List<Category>
        {
            new Category {cid = 1, cname = "Electric", mota = "Hang dien tu"},
            new Category {cid = 2, cname= "Book", mota = "Sach"}
        };

        public static List<Product> Products = new List<Product>
        {
            new Product {pid = 1, pname = "Laptop", mota = "May tinh", gia = 3000, cid = 1},
            new Product {pid = 2, pname = "Television", mota = "Tv", gia = 3000, cid = 1},
            new Product {pid = 3, pname = "StoryBook", mota = "Truyen", gia = 3000, cid = 2},
            new Product {pid = 4, pname = "TextBook", mota = "Sach giao khoa", gia = 3000, cid = 2}
        };
    }
}
