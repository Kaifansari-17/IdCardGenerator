using IdCardGenerator.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;

public class AdminController : Controller
{
    private readonly IConfiguration _config;

    public AdminController(IConfiguration config)
    {
        _config = config;
    }

    private SqlConnection GetConnection()
    {
        return new SqlConnection(_config.GetConnectionString("dbcs"));
    }

    public IActionResult Dashboard()
    {
        // Only Admin
        if (HttpContext.Session.GetString("UserType") != "Admin")
            return Unauthorized();

        int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        int entityId = HttpContext.Session.GetInt32("EntityId") ?? 0;
        string userType = HttpContext.Session.GetString("UserType") ?? "";

        if (userId == 0)
            return RedirectToAction("Login", "Account");

        // 🚀 Non-admin directly go to their Entity list
        if (userType != "Admin")
        {
            return RedirectToAction("Index", "Person", new { entityId = entityId });
        }

        List<EntityDashboardVM> list = new();

        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new SqlCommand("sp_EntityWiseCount", con);
        cmd.CommandType = CommandType.StoredProcedure;

        con.Open();
        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            list.Add(new EntityDashboardVM
            {
                EntityId = (int)dr["EntityId"],
                EntityName = dr["EntityName"].ToString(),
                EntityType = dr["EntityType"].ToString(),
                TotalPersons = (int)dr["TotalPersons"]
            });
        }

        return View(list);
    }
}
