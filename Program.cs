using OfficeOpenXml;
using System.ComponentModel;



var builder = WebApplication.CreateBuilder(args);



// ? THIS IS THE CORRECT LINE FOR YOUR VERSION
//QuestPDF.Settings.License = LicenseType.Community;

// ? Required for EPPlus 8.1+
ExcelPackage.License.SetNonCommercialPersonal("Mohammed Kaif Ansari");


builder.Services.AddControllersWithViews();

builder.Services.AddSession();
// ? REGISTER SERVICES (VERY IMPORTANT)
builder.Services.AddScoped<ExcelReaderService>();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<RazorViewToStringRenderer>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();


app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
