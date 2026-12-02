using ontap2.Models;

namespace ontap2.Data
{
    public class ldata
    {
        public static List<Category> C = new List<Category>
        {
            new Category {cid = 1, cname = "dong vat"},
            new Category {cid = 2, cname = "thuc vat"}
        };
        public static List<Product> P = new List<Product>
        {
            new Product {pid = 1, pname = "cay", mota = "nhieu la", cid = 1},
            new Product {pid = 2, pname = "co", mota = "thap", cid = 1},
            new Product {pid = 3, pname = "cho", mota = "4 chan", cid = 2},
            new Product {pid = 4, pname = "ga", mota = "2 chan", cid = 2}
        };
    }
}
