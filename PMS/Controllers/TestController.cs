using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ProductManagementSystem.Controllers
{
    public class TestController : Controller
    {
        private readonly IConfiguration _config;

        public TestController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            string connStr = _config.GetConnectionString("DefaultConnection");
            string message;

            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    message = "✅ Connection successful! Connected to MySQL at 192.168.1.101.";
                }
            }
            catch (Exception ex)
            {
                message = "❌ Connection failed: " + ex.Message;
            }

            return Content(message);
        }
    }
}
