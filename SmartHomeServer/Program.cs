var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Đăng ký DbContext (nhớ thay chuỗi kết nối bằng chuỗi của bạn trong hàm OnConfiguring)
builder.Services.AddDbContext<SmartHomeServer.Models.SmartHomeDbContext>();

// Đăng ký Mqtt Service chạy ngầm
builder.Services.AddHostedService<SmartHomeServer.Services.MqttBackgroundService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
