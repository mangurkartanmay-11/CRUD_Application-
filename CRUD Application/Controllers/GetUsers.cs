using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace CRUD_Application.Controllers
{
    public class GetUsersController : Controller
    {
        private readonly string _connectionString = "YOUR_CONNECTION_STRING_HERE";

        // Dashboard view
        public IActionResult Index()
        {
            return View();
        }

        // API to fetch all users
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = new List<object>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT UserName, CreatedDate, ImageData_Binary FROM Users", conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new
                            {
                                UserName = reader["UserName"] != DBNull.Value
                                            ? reader["UserName"].ToString()
                                            : "Unknown",
                                CreatedDate = reader["CreatedDate"] != DBNull.Value
                                              ? ((DateTime)reader["CreatedDate"]).ToString("dd MMM yyyy")
                                              : "N/A",
                                ImageData = reader["ImageData_Binary"] != DBNull.Value
                                            ? Convert.ToBase64String((byte[])reader["ImageData_Binary"])
                                            : null
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }

            return Json(users);
        }
    }
}
