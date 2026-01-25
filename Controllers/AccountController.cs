using IdCardGenerator.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

public class AccountController : Controller
{
    private readonly IConfiguration _config;

    public AccountController(IConfiguration config)
    {
        _config = config;
    }

    private SqlConnection GetConnection()
    {
        return new SqlConnection(_config.GetConnectionString("dbcs"));
    }

    // ---------------- LOGIN ----------------
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        using (SqlConnection con = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("sp_GetUserByUsername", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserName", username);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string storedHash = dr["Password"].ToString();

                if (PasswordServices.VerifyPassword(password, storedHash))
                {
                    HttpContext.Session.SetInt32("UserId", Convert.ToInt32(dr["UserId"]));
                    HttpContext.Session.SetString("UserName", dr["UserName"].ToString());
                    HttpContext.Session.SetString("UserType", dr["UserType"].ToString());
                    HttpContext.Session.SetInt32("EntityId", Convert.ToInt32(dr["EntityId"]));

                    return RedirectToAction("Dashboard", "Admin");
                }
            }

            ViewBag.Message = "Invalid Username or Password";
            return View();
        }
    }


    // ---------------- REGISTER ----------------
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(User user)
    {
        string hashedPassword = PasswordServices.HashPassword(user.Password);

        using (SqlConnection con = GetConnection())
        {
            SqlCommand cmd = new SqlCommand("sp_RegisterUser", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserName", user.UserName);
            cmd.Parameters.AddWithValue("@Password", hashedPassword);
            cmd.Parameters.AddWithValue("@EntityId", user.EntityId);
            cmd.Parameters.AddWithValue("@UserType", user.UserType);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        return RedirectToAction("Login");
    }


    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
    public IActionResult Profile()
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
            return RedirectToAction("Login");

        return View();
    }

}
