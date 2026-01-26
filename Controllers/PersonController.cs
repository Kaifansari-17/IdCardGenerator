using IdCardGenerator.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System.Data;
using System.Reflection;

namespace IdCardGenerator.Controllers
{
    public class PersonController : Controller
    {
        private readonly IConfiguration _config;

        public PersonController(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(
                _config.GetConnectionString("dbcs"));
        }



        //public IActionResult Index(string search = "")
        //{
        //    List<Person> list = new();

        //    using SqlConnection con = GetConnection();
        //    SqlCommand cmd = new("sp_SearchPerson", con);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@Search", search ?? "");

        //    con.Open();
        //    SqlDataReader dr = cmd.ExecuteReader();

        //    while (dr.Read())
        //    {
        //        list.Add(new Person
        //        {
        //            PersonId = (int)dr["PersonId"],
        //            PersonType = dr["PersonType"].ToString(),
        //            FirstName = dr["FirstName"].ToString(),
        //            LastName = dr["LastName"].ToString(),
        //            Email = dr["Email"] as string,
        //            MobileNo = dr["MobileNo"] as string,
        //            Course = dr["Course"] as string,
        //            Department = dr["Department"] as string,
        //            PhotoPath = dr["PhotoPath"] as string
        //        });
        //    }

        //    ViewBag.Search = search;
        //    return View(list);
        //}

        public IActionResult Index(int? entityId, string search = "")
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int sessionEntityId = HttpContext.Session.GetInt32("EntityId") ?? 0;
            string userType = HttpContext.Session.GetString("UserType");

            if (userId == 0)
                return RedirectToAction("Login", "Account");

            // 🔐 Non-admin can ONLY see their own entity
            if (userType != "Admin")
            {
                entityId = sessionEntityId;
            }

            List<Person> list = new();

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_SearchPerson", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Search", search ?? "");
            cmd.Parameters.AddWithValue("@EntityId", entityId);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Person
                {
                    PersonId = (int)dr["PersonId"],
                    PersonType = dr["PersonType"].ToString(),
                    FirstName = dr["FirstName"].ToString(),
                    LastName = dr["LastName"].ToString(),
                    Email = dr["Email"].ToString(),
                    MobileNo = dr["MobileNo"].ToString(),
                    Course = dr["Course"]?.ToString(),
                    Department = dr["Department"]?.ToString(),
                    PhotoPath = dr["PhotoPath"]?.ToString()
                });
            }

            ViewBag.Search = search;
            ViewBag.EntityId = entityId;

            return View(list);
        }



        // CREATE
        public IActionResult Create()
        {
            return View();
        }

        // ================= CREATE (POST) =================
        [HttpPost]
        public IActionResult Create(Person model, IFormFile Photo)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int entityId = HttpContext.Session.GetInt32("EntityId") ?? 0;

            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }


            try
            {
                    string photoPath = null;

                    if (Photo != null && Photo.Length > 0)
                    {
                        string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        Directory.CreateDirectory(folder);

                        string fileName = Guid.NewGuid() + Path.GetExtension(Photo.FileName);
                        string fullPath = Path.Combine(folder, fileName);

                        using var stream = new FileStream(fullPath, FileMode.Create);
                        Photo.CopyTo(stream);

                        photoPath = "/uploads/" + fileName;
                    }


                    using SqlConnection con = GetConnection();
                    using SqlCommand cmd = new SqlCommand("sp_InsertPerson", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PersonType", model.PersonType);
                    cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", model.LastName);
                    cmd.Parameters.AddWithValue("@Gender", (object?)model.Gender ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhotoPath", (object?)photoPath ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MobileNo", (object?)model.MobileNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object?)model.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@City", (object?)model.City ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@State", (object?)model.State ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Pincode", (object?)model.Pincode ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@AadhaarNo", (object?)model.AadhaarNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PANNo", (object?)model.PANNo ?? DBNull.Value);

                    // Student
                    cmd.Parameters.AddWithValue("@RollNo", (object?)model.RollNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Course", (object?)model.Course ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Standard", (object?)model.Standard ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Division", (object?)model.Division ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AdmissionDate", (object?)model.AdmissionDate ?? DBNull.Value);

                    // Employee
                    cmd.Parameters.AddWithValue("@EmployeeCode", (object?)model.EmployeeCode ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Department", (object?)model.Department ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Designation", (object?)model.Designation ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DateOfJoining", (object?)model.DateOfJoining ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Salary", (object?)model.Salary ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedBy", userId);
                    cmd.Parameters.AddWithValue("@EntityId", entityId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                    return View(model);
                }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("UserType") != "Admin")
                return Unauthorized();

            Person model = new();

            using SqlConnection con = GetConnection();
            SqlCommand cmd = new("sp_GetPersonById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PersonId", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                model.PersonId = (int)dr["PersonId"];
                model.PersonType = dr["PersonType"].ToString();
                model.FirstName = dr["FirstName"].ToString();
                model.LastName = dr["LastName"].ToString();
                model.Gender = dr["Gender"]?.ToString();
                model.DateOfBirth = dr["DateOfBirth"] as DateTime?;

                model.Email = dr["Email"]?.ToString();
                model.MobileNo = dr["MobileNo"]?.ToString();
                model.Address = dr["Address"]?.ToString();
                model.City = dr["City"]?.ToString();
                model.State = dr["State"]?.ToString();
                model.Pincode = dr["Pincode"]?.ToString();

                model.AadhaarNo = dr["AadhaarNo"]?.ToString();
                model.PANNo = dr["PANNo"]?.ToString();

                model.RollNo = dr["RollNo"]?.ToString();
                model.Course = dr["Course"]?.ToString();
                model.Standard = dr["Standard"]?.ToString();
                model.Division = dr["Division"]?.ToString();
                model.AdmissionDate = dr["AdmissionDate"] as DateTime?;

                model.EmployeeCode = dr["EmployeeCode"]?.ToString();
                model.Department = dr["Department"]?.ToString();
                model.Designation = dr["Designation"]?.ToString();
                model.DateOfJoining = dr["DateOfJoining"] as DateTime?;
                model.Salary = dr["Salary"] as decimal?;
            }

            return View(model);
        }


        [HttpPost]
        public IActionResult Edit(Person model, IFormFile Photo)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int entityId = HttpContext.Session.GetInt32("EntityId") ?? 0;

            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }


            string photoPath = model.PhotoPath;

            if (Photo != null && Photo.Length > 0)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(Photo.FileName);
                string fullPath = Path.Combine(folder, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                Photo.CopyTo(stream);

                photoPath = "/uploads/" + fileName;
            }

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdatePerson", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PersonId", model.PersonId);

            cmd.Parameters.AddWithValue("@PersonType", model.PersonType);
            cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
            cmd.Parameters.AddWithValue("@LastName", model.LastName);
            cmd.Parameters.AddWithValue("@Gender", (object?)model.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PhotoPath", (object?)photoPath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MobileNo", (object?)model.MobileNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)model.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@City", (object?)model.City ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@State", (object?)model.State ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Pincode", (object?)model.Pincode ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@AadhaarNo", (object?)model.AadhaarNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PANNo", (object?)model.PANNo ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@RollNo", (object?)model.RollNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Course", (object?)model.Course ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Standard", (object?)model.Standard ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Division", (object?)model.Division ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AdmissionDate", (object?)model.AdmissionDate ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@EmployeeCode", (object?)model.EmployeeCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Department", (object?)model.Department ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Designation", (object?)model.Designation ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfJoining", (object?)model.DateOfJoining ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Salary", (object?)model.Salary ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EntityId", entityId);
            cmd.Parameters.AddWithValue("@ModifiedBy", userId);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }



        public IActionResult Delete(int id)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int entityId = HttpContext.Session.GetInt32("EntityId") ?? 0;

            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            using SqlConnection con = GetConnection();
            SqlCommand cmd = new("sp_DeletePerson", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PersonId", id);
            cmd.Parameters.AddWithValue("@DeletedBy", userId);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }


        // ================= DYNAMIC EXCEL UPLOAD =================
        [HttpPost]
        public IActionResult UploadExcel(IFormFile file)
        {
          

            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select an Excel file.";
                return RedirectToAction("Index");
            }

            // ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            try
            {
                using var package = new ExcelPackage(file.OpenReadStream());
                var sheet = package.Workbook.Worksheets[0];

                if (sheet.Dimension == null)
                {
                    TempData["Error"] = "Excel is empty.";
                    return RedirectToAction("Index");
                }

                // 1️⃣ Read Header → Column Index mapping
                Dictionary<string, int> columnMap = new();

                for (int col = 1; col <= sheet.Dimension.Columns; col++)
                {
                    string header = sheet.Cells[1, col].Text.Trim();
                    if (!string.IsNullOrEmpty(header))
                    {
                        columnMap[header.ToLower()] = col;
                    }
                }

                // 2️⃣ Get Person properties
                PropertyInfo[] properties = typeof(Person).GetProperties();

                // 3️⃣ Loop rows
                for (int row = 2; row <= sheet.Dimension.Rows; row++)
                {
                    Person model = new Person();

                    foreach (var prop in properties)
                    {
                        string propName = prop.Name.ToLower();

                        // If Excel doesn't have this column → skip
                        if (!columnMap.ContainsKey(propName))
                            continue;

                        int colIndex = columnMap[propName];
                        string cellValue = sheet.Cells[row, colIndex].Text;

                        if (string.IsNullOrWhiteSpace(cellValue))
                            continue;

                        // Convert & assign value
                        object? value = ConvertValue(cellValue, prop.PropertyType);
                        prop.SetValue(model, value);
                    }

                    // Skip empty rows
                    if (string.IsNullOrWhiteSpace(model.FirstName))
                        continue;

                    InsertPersonDynamic(model);
                }

                TempData["Success"] = "Excel uploaded successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        // ================= DYNAMIC INSERT =================
        //private void InsertPersonDynamic(Person model)
        //{
        //    int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        //    int entityId = HttpContext.Session.GetInt32("EntityId") ?? 0;

        //    using SqlConnection con = GetConnection();
        //    using SqlCommand cmd = new SqlCommand("sp_InsertPerson", con);
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    // Add ALL parameters dynamically
        //    foreach (PropertyInfo prop in typeof(Person).GetProperties())
        //    {
        //        if (prop.Name == "PersonId") continue;

        //        object? value = prop.GetValue(model);
        //        cmd.Parameters.AddWithValue(
        //            "@" + prop.Name,
        //            value ?? DBNull.Value
        //        );
        //    }
        //    cmd.Parameters.AddWithValue("@CreatedBy",userId);
        //    cmd.Parameters.AddWithValue("@EntityId", entityId);

        //    con.Open();
        //    cmd.ExecuteNonQuery();
        //}


        private void InsertPersonDynamic(Person model)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int entityId = HttpContext.Session.GetInt32("EntityId") ?? 0;

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertPerson", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PersonType", model.PersonType);
            cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
            cmd.Parameters.AddWithValue("@LastName", model.LastName);
            cmd.Parameters.AddWithValue("@Gender", (object?)model.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MobileNo", (object?)model.MobileNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)model.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@City", (object?)model.City ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@State", (object?)model.State ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Pincode", (object?)model.Pincode ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@AadhaarNo", (object?)model.AadhaarNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PANNo", (object?)model.PANNo ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@RollNo", (object?)model.RollNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Course", (object?)model.Course ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Standard", (object?)model.Standard ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Division", (object?)model.Division ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AdmissionDate", (object?)model.AdmissionDate ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@EmployeeCode", (object?)model.EmployeeCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Department", (object?)model.Department ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Designation", (object?)model.Designation ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfJoining", (object?)model.DateOfJoining ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Salary", (object?)model.Salary ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@PhotoPath", (object?)model.PhotoPath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedBy", userId);
            cmd.Parameters.AddWithValue("@EntityId", entityId);

            con.Open();
            cmd.ExecuteNonQuery();
        }


        // ================= TYPE CONVERSION =================
        private object? ConvertValue(string value, Type targetType)
        {
            if (targetType == typeof(string))
                return value;

            if (targetType == typeof(int) || targetType == typeof(int?))
                return int.TryParse(value, out int i) ? i : null;

            if (targetType == typeof(decimal) || targetType == typeof(decimal?))
                return decimal.TryParse(value, out decimal d) ? d : null;

            if (targetType == typeof(DateTime) || targetType == typeof(DateTime?))
                return DateTime.TryParse(value, out DateTime dt) ? dt : null;

            if (targetType == typeof(bool) || targetType == typeof(bool?))
                return value == "1" || value.ToLower() == "true";

            return null;
        }


        //[HttpPost]
        //public IActionResult UploadPhoto(int PersonId, IFormFile Photo)
        //{

        //    if (Photo == null || Photo.Length == 0)
        //        return RedirectToAction("Index");

        //    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

        //    if (!Directory.Exists(uploadsFolder))
        //        Directory.CreateDirectory(uploadsFolder);

        //    string fileName = Guid.NewGuid() + Path.GetExtension(Photo.FileName);
        //    string filePath = Path.Combine(uploadsFolder, fileName);

        //    using (var stream = new FileStream(filePath, FileMode.Create))
        //    {
        //        Photo.CopyTo(stream);
        //    }

        //    using SqlConnection con = GetConnection();
        //    using SqlCommand cmd = new SqlCommand(
        //        "UPDATE Person SET PhotoPath=@PhotoPath WHERE PersonId=@PersonId", con);

        //    cmd.Parameters.AddWithValue("@PhotoPath", "/uploads/" + fileName);
        //    cmd.Parameters.AddWithValue("@PersonId", PersonId);

        //    con.Open();
        //    cmd.ExecuteNonQuery();

        //    return RedirectToAction("Index");
        //}


        [HttpPost]
        public IActionResult UploadPhoto(int PersonId, IFormFile Photo, string CapturedImage)
        {
            string photoPath = null;

            // OPTION 1: File upload
            if (Photo != null && Photo.Length > 0)
            {
                photoPath = SaveFile(Photo);
            }
            // OPTION 2: Camera image (base64)
            else if (!string.IsNullOrEmpty(CapturedImage))
            {
                var base64Data = CapturedImage.Split(',')[1];
                byte[] imageBytes = Convert.FromBase64String(base64Data);

                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + ".png";
                string filePath = Path.Combine(folder, fileName);

                System.IO.File.WriteAllBytes(filePath, imageBytes);

                photoPath = "/uploads/" + fileName;
            }

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Person SET PhotoPath=@PhotoPath WHERE PersonId=@PersonId", con);

            cmd.Parameters.AddWithValue("@PhotoPath", (object?)photoPath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PersonId", PersonId);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        private string SaveFile(IFormFile file)
        {
            string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            string path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            file.CopyTo(stream);

            return "/uploads/" + fileName;
        }

    }

}
