using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace PMS.Controllers
{
    public class ProductController : Controller
    {
        private readonly IConfiguration _config;

        public ProductController(IConfiguration config)
        {
            _config = config;
        }

        // 🟢 Show all products
        public IActionResult Index()
        {
            List<dynamic> products = new List<dynamic>();
            string connStr = _config.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM products";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new
                    {
                        Id = reader["id"],
                        Name = reader["name"],
                        Description = reader["description"],
                        Price = reader["price"],
                        Quantity = reader["quantity"]
                    });
                }
            }

            return View(products);
        }

        // 🟢 Create - Show form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 🟢 Create - Handle submission
        [HttpPost]
        public IActionResult Create(string name, string description, decimal price, int quantity)
        {
            string connStr = _config.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO products (name, description, price, quantity) VALUES (@n, @d, @p, @q)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@d", description);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@q", quantity);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // 🟠 Edit - Show form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            string connStr = _config.GetConnectionString("DefaultConnection");
            dynamic product = null;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM products WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    product = new
                    {
                        Id = reader["id"],
                        Name = reader["name"],
                        Description = reader["description"],
                        Price = reader["price"],
                        Quantity = reader["quantity"]
                    };
                }
            }

            return View(product);
        }

        // 🟠 Edit - Handle update
        [HttpPost]
        public IActionResult Edit(int id, string name, string description, decimal price, int quantity)
        {
            string connStr = _config.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE products SET name=@n, description=@d, price=@p, quantity=@q WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@d", description);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@q", quantity);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // 🔴 Delete Product
        [HttpGet]
        public IActionResult Delete(int id)
        {
            string connStr = _config.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM products WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            string connStr = _config.GetConnectionString("DefaultConnection");
            object product = null;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM products WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    product = new
                    {
                        id = reader["id"],
                        name = reader["name"].ToString(),
                        description = reader["description"].ToString(),
                        price = reader["price"].ToString(),
                        quantity = reader["quantity"].ToString()
                    };
                }
            }

            return Json(product);
        }

    }

}
