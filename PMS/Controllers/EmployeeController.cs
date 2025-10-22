using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace PMS.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IConfiguration _config;

        public EmployeeController(IConfiguration config)
        {
            _config = config;
        }

        // ✅ List Employees
        public IActionResult Index()
        {
            List<dynamic> employees = new();

            string connStr = _config.GetConnectionString("DefaultConnection");
            using MySqlConnection conn = new(connStr);
            conn.Open();

            string query = "SELECT * FROM employees ORDER BY id DESC";
            MySqlCommand cmd = new(query, conn);
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(new
                {
                    Id = reader["id"],
                    Name = reader["name"],
                    Role = reader["role"],
                    Email = reader["email"],
                    Phone = reader["phone"],
                    Salary = reader["salary"],
                    JoinedDate = Convert.ToDateTime(reader["joined_date"]).ToString("yyyy-MM-dd")
                });
            }

            return View(employees);
        }

        // ✅ Add Employee (GET)
        public IActionResult Add()
        {
            return View();
        }

        // ✅ Add Employee (POST)
        [HttpPost]
        public IActionResult Add(string name, string role, string email, string phone, decimal salary, DateTime joined_date)
        {
            string connStr = _config.GetConnectionString("DefaultConnection");
            using MySqlConnection conn = new(connStr);
            conn.Open();

            string query = "INSERT INTO employees (name, role, email, phone, salary, joined_date) VALUES (@name, @role, @email, @phone, @salary, @joined_date)";
            MySqlCommand cmd = new(query, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@salary", salary);
            cmd.Parameters.AddWithValue("@joined_date", joined_date);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        // ✅ Delete Employee
        public IActionResult Delete(int id)
        {
            string connStr = _config.GetConnectionString("DefaultConnection");
            using MySqlConnection conn = new(connStr);
            conn.Open();

            string query = "DELETE FROM employees WHERE id = @id";
            MySqlCommand cmd = new(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}
