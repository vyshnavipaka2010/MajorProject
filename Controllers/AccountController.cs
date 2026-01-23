using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;
using XRayDiagnosticSystem.Data;
using XRayDiagnosticSystem.Models;

namespace XRayDiagnosticSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly DatabaseHelper _dbHelper;

        public AccountController(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string identifier, string password)
        {
            // identifier can be Username or Email
            string query = "SELECT * FROM Users WHERE (Username = @Id OR Email = @Id) AND PasswordHash = @Password";
            SqlParameter[] parameters = {
                new SqlParameter("@Id", identifier),
                new SqlParameter("@Password", password) // In a real app, verify hash
            };

            DataTable dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, row["Username"].ToString() ?? ""),
                    new Claim(ClaimTypes.Email, row["Email"].ToString() ?? ""),
                    new Claim(ClaimTypes.NameIdentifier, row["UserID"].ToString() ?? ""),
                    new Claim(ClaimTypes.Role, row["Role"].ToString() ?? "Patient")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid credentials";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string FullName, string Email, int Age, string ContactNumber, string Username, string password)
        {
            try
            {
                // Basic cleanup
                FullName = FullName?.Trim() ?? "";
                Email = Email?.Trim() ?? "";
                Username = Username?.Trim() ?? "";
                password = password?.Trim() ?? "";

                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(password))
                {
                    ViewBag.Error = "Username, Email, and Password are required.";
                    return View();
                }

                string query = "INSERT INTO Users (Username, Email, PasswordHash, FullName, Age, ContactNumber, Role) VALUES (@Username, @Email, @Password, @FullName, @Age, @Contact, 'Patient')";
                SqlParameter[] parameters = {
                    new SqlParameter("@Username", Username),
                    new SqlParameter("@Email", Email),
                    new SqlParameter("@Password", password),
                    new SqlParameter("@FullName", FullName),
                    new SqlParameter("@Age", Age),
                    new SqlParameter("@Contact", (object)ContactNumber ?? DBNull.Value)
                };

                await _dbHelper.ExecuteNonQueryAsync(query, parameters);
                TempData["Success"] = "Successfully registered! Please log in.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Registration failed: {ex.Message} (Type: {ex.GetType().Name})";
                if (ex.InnerException != null) ViewBag.Error += " | Inner: " + ex.InnerException.Message;
                
                // Preserve inputs for the user
                ViewBag.FullName = FullName;
                ViewBag.Email = Email;
                ViewBag.Age = Age;
                ViewBag.ContactNumber = ContactNumber;
                ViewBag.Username = Username;
                
                return View();
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
