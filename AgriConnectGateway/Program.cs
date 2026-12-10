var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient("FarmerApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:FarmerApi"]!));
builder.Services.AddHttpClient("SupplierApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:SupplierApi"]!));
builder.Services.AddHttpClient("OfficerApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:OfficerApi"]!));
builder.Services.AddHttpClient("AdminApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:AdminApi"]!));
var app = builder.Build();

app.UseCors("FrontendPolicy");

if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.Run();