using KiemTra1.Models;

namespace KiemTra1.data
{
    public class seeddt
    {
        public static List<Category> Categories = new List<Category>
        {
            new Category {cid = 1, cname = "Electric", mota = "Hang dien tu"},
            new Category {cid = 2, cname = "Book", mota = "Sach"},
        };

        public static List<Product> Products = new List<Product>
        { 
            new Product {pid = 1, pname = "Laptop", gia = 5000, mota = "May tinh", cid = 1},
            new Product {pid = 2, pname = "TV", gia = 5000, mota = "Ti vi", cid = 1},
            new Product {pid = 3, pname = "StoryBook", gia = 5000, mota = "Truyen", cid = 2},
            new Product {pid = 4, pname = "TextBook", gia = 5000, mota = "Sach giao khoa", cid = 2}
        };
    }
}
