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
        { }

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


    // ================= ENTITY =================
    public IActionResult EntityList()
    {
        List<Entity> list = new();

        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_GetEntities", con);
        cmd.CommandType = CommandType.StoredProcedure;

        con.Open();
        var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new Entity
            {
                Id = (int)dr["Id"],
                EntityName = dr["EntityName"].ToString(),
                EntityType = dr["EntityType"].ToString()
            });
        }

        return View(list);
    }

    public IActionResult CreateEntity() => View();

    [HttpPost]
    public IActionResult CreateEntity(Entity model)
    {
        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_InsertEntity", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@EntityName", model.EntityName);
        cmd.Parameters.AddWithValue("@EntityType", model.EntityType);

        con.Open();
        cmd.ExecuteNonQuery();

        return RedirectToAction("EntityList");
    }

    public IActionResult EditEntity(int id)
    {
        Entity model = new();

        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("SELECT * FROM Entity WHERE Id=@Id", con);
        cmd.Parameters.AddWithValue("@Id", id);

        con.Open();
        var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            model.Id = (int)dr["Id"];
            model.EntityName = dr["EntityName"].ToString();
            model.EntityType = dr["EntityType"].ToString();
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult EditEntity(Entity model)
    {
        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_UpdateEntity", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Id", model.Id);
        cmd.Parameters.AddWithValue("@EntityName", model.EntityName);
        cmd.Parameters.AddWithValue("@EntityType", model.EntityType);

        con.Open();
        cmd.ExecuteNonQuery();

        return RedirectToAction("EntityList");
    }

    public IActionResult DeleteEntity(int id)
    {
        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_DeleteEntity", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Id", id);

        con.Open();
        cmd.ExecuteNonQuery();

        return RedirectToAction("EntityList");
    }

    // ================= USER =================
    public IActionResult UserList()
    {
        List<User> list = new();

        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_GetUsers", con);
        cmd.CommandType = CommandType.StoredProcedure;

        con.Open();
        var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new User
            {
                UserId = (int)dr["UserId"],
                UserName = dr["UserName"].ToString(),
                UserType = dr["UserType"].ToString(),
                EntityId = (int)dr["EntityId"]
            });
        }

        return View(list);
    }

    public IActionResult CreateUser()
    {
        ViewBag.Entities = GetEntities();
        return View();
    }

    [HttpPost]
    public IActionResult CreateUser(User model)
    {
        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_InsertUser", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@UserName", model.UserName);
        cmd.Parameters.AddWithValue("@Password", model.Password); // hash later
        cmd.Parameters.AddWithValue("@EntityId", model.EntityId);
        cmd.Parameters.AddWithValue("@UserType", model.UserType);

        con.Open();
        cmd.ExecuteNonQuery();

        return RedirectToAction("UserList");
    }

    public IActionResult EditUser(int id)
    {
        User model = new();
        ViewBag.Entities = GetEntities();

        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("SELECT * FROM Users WHERE UserId=@UserId", con);
        cmd.Parameters.AddWithValue("@UserId", id);

        con.Open();
        var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            model.UserId = (int)dr["UserId"];
            model.UserName = dr["UserName"].ToString();
            model.Password = dr["Password"].ToString();
            model.EntityId = (int)dr["EntityId"];
            model.UserType = dr["UserType"].ToString();
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult EditUser(User model)
    {
        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_UpdateUser", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@UserId", model.UserId);
        cmd.Parameters.AddWithValue("@UserName", model.UserName);
        cmd.Parameters.AddWithValue("@Password", model.Password);
        cmd.Parameters.AddWithValue("@EntityId", model.EntityId);
        cmd.Parameters.AddWithValue("@UserType", model.UserType);

        con.Open();
        cmd.ExecuteNonQuery();

        return RedirectToAction("UserList");
    }

    public IActionResult DeleteUser(int id)
    {
        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_DeleteUser", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@UserId", id);

        con.Open();
        cmd.ExecuteNonQuery();

        return RedirectToAction("UserList");
    }

    // Helper
    private List<Entity> GetEntities()
    {
        List<Entity> list = new();

        using SqlConnection con = GetConnection();
        using SqlCommand cmd = new("sp_GetEntities", con);
        cmd.CommandType = CommandType.StoredProcedure;

        con.Open();
        var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new Entity
            {
                Id = (int)dr["Id"],
                EntityName = dr["EntityName"].ToString(),
                EntityType = dr["EntityType"].ToString()
            });
        }

        return list;
    }
}
