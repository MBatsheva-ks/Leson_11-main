using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//---------------------טיפול בהזרקות---------------
// Add services to the container.
//2 השורות הבאות מבצעות פעולה זהה : הזרקת מחלקה לוגית לממשק לוגי תואם
//builder.Services.AddScoped(typeof(IBll_IServices.IOrders), typeof(Bll_Services.Orders));
builder.Services.AddScoped<IBll.IJewelry, Bll.Jewelry>();
builder.Services.AddScoped<Dal.IDal.Idal_Jewelry, Dal.Jewerly>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//הזרקה יחודית למחלקה של מסד הנתונים
//builder.Services.AddDbContext<Dal.models.JewelryShopMContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).LogTo(Console.WriteLine));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
