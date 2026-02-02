using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.IO;
using CRUD_Application.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace CRUD_Application.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connectionString;

        public AccountController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET Signup page
        [HttpGet]
        public IActionResult Signup()
        {
            var existingUsers = new List<object>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT MobileNo, LoginName FROM Users", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingUsers.Add(new
                        {
                            MobileNo = reader["MobileNo"]?.ToString(),
                            LoginName = reader["LoginName"]?.ToString()
                        });
                    }
                }
            }

            ViewBag.ExistingUsers = JsonConvert.SerializeObject(existingUsers);

            return View();
        }



        // POST Signup
        [HttpPost]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            // ModelState validation for required fields
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                byte[] imageData;

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    // User uploaded image
                    using (var ms = new MemoryStream())
                    {
                        await model.ImageFile.CopyToAsync(ms);
                        imageData = ms.ToArray();
                    }
                }
                else
                {
                    // No image selected → use default image
                    var defaultImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profile.png");
                    imageData = await System.IO.File.ReadAllBytesAsync(defaultImagePath);
                }

                // Insert into DB
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_InsertUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 50).Value = model.LoginName;
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = model.UserName;
                    cmd.Parameters.Add("@UserPass", SqlDbType.NVarChar, 255).Value = model.UserPass;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object)model.Email ?? DBNull.Value;
                    cmd.Parameters.Add("@MobileNo", SqlDbType.NVarChar, 20).Value = (object)model.MobileNo ?? DBNull.Value;
                    cmd.Parameters.Add("@Country", SqlDbType.NVarChar, 50).Value = (object)model.Country ?? DBNull.Value;
                    cmd.Parameters.Add("@ImageData", SqlDbType.VarBinary).Value = imageData;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "User registered successfully!";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View(model);
            }
        }



        // GET Login page (optional)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LoginUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName", model.UserName);
                cmd.Parameters.AddWithValue("@UserPass", model.UserPass);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        ModelState.AddModelError("", "Login failed.");
                        return View(model);
                    }

                    string status = reader["LoginStatus"].ToString();

                    // 🔹 DECISION GATE
                    if (status == "Success")
                    {
                        return RedirectToAction("Dashboard", new
                        {
                            userName = reader["UserName"].ToString()
                        });
                    }

                    else if (status == "WrongPassword")
                    {
                        ModelState.AddModelError("", "Password is incorrect");
                    }
                    else if (status == "UserNotFound")
                    {
                        ModelState.AddModelError("", "Username not found");
                    }
                }
            }

            return View(model);
        }




        // GET: Dashboard
        [HttpGet]
        public IActionResult Dashboard(string userName)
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
                        ViewBag.UserName = reader["UserName"].ToString();
                        ViewBag.Email = reader["Email"].ToString();
                        ViewBag.MobileNo = reader["MobileNo"].ToString();
                        ViewBag.Country = reader["Country"].ToString();
                        ViewBag.CreatedDate = reader["CreatedDate"];
                        ViewBag.ImageData = reader["ImageData_Binary"] != DBNull.Value
                            ? Convert.ToBase64String((byte[])reader["ImageData_Binary"])
                            : null;
                    }
                }
            }

            return View();
        }


    }
}
