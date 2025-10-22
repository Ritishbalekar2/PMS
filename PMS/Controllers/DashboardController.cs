using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace PMS.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IConfiguration _config;

        public DashboardController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            string connStr = _config.GetConnectionString("DefaultConnection");

            int totalProducts = 0;
            int totalQuantity = 0;
            decimal totalValue = 0;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT COUNT(*) AS totalProducts, SUM(quantity) AS totalQuantity, SUM(price * quantity) AS totalValue FROM products";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    totalProducts = reader["totalProducts"] == DBNull.Value ? 0 : Convert.ToInt32(reader["totalProducts"]);
                    totalQuantity = reader["totalQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["totalQuantity"]);
                    totalValue = reader["totalValue"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["totalValue"]);
                }
            }

            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalQuantity = totalQuantity;
            ViewBag.TotalValue = totalValue;

            // Fetch low-stock products
            List<dynamic> lowStock = new List<dynamic>();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string lowQuery = "SELECT * FROM products WHERE quantity < 5";
                MySqlCommand cmd = new MySqlCommand(lowQuery, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lowStock.Add(new
                    {
                        Id = reader["id"],
                        Name = reader["name"],
                        Quantity = reader["quantity"]
                    });
                }
            }

            ViewBag.LowStock = lowStock;
            return View();
        }
    }
}
