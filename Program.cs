using Microsoft.EntityFrameworkCore;
using dotnet_crud_api_027.Data; // pastikan sesuai namespace kamu

var builder = WebApplication.CreateBuilder(args);

// ?? Tambahkan layanan DbContext menggunakan SQL Server
builder.Services.AddDbContext<AplikasiDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ?? Add services to the container
builder.Services.AddControllers();

// ?? Swagger / OpenAPI (buat dokumentasi API)
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ?? Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
