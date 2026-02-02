using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace CRUD_Application.Controllers
{
    public class DashboardController : Controller
    {
        private readonly string _connectionString;

        public DashboardController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Dashboard view for logged-in user
        [HttpGet]
        public IActionResult Index(string userName)
        {
            if (string.IsNullOrEmpty(userName))
                return RedirectToAction("Login", "Account");

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE UserName = @UserName", conn))
                {
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ViewBag.UserName = reader["UserName"] != DBNull.Value ? reader["UserName"].ToString() : "Unknown User";
                            ViewBag.Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "";
                            ViewBag.MobileNo = reader["MobileNo"] != DBNull.Value ? reader["MobileNo"].ToString() : "";
                            ViewBag.Country = reader["Country"] != DBNull.Value ? reader["Country"].ToString() : "";
                            ViewBag.CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)reader["CreatedDate"] : null;
                            ViewBag.ImageData = reader["ImageData_Binary"] != DBNull.Value
                                ? Convert.ToBase64String((byte[])reader["ImageData_Binary"])
                                : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                return StatusCode(500, "Internal server error: " + ex.Message);
            }

            return View();
        }

        // API to fetch all users (for "Users" button)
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
                                UserName = reader["UserName"]?.ToString() ?? "",
                                CreatedDate = reader["CreatedDate"] != DBNull.Value
                                              ? ((DateTime)reader["CreatedDate"]).ToString("dd MMM yyyy")
                                              : "",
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
