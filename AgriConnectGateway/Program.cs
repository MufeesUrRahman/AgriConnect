var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient("FarmerApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:FarmerApi"]!));
builder.Services.AddHttpClient("SupplierApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:SupplierApi"]!));
builder.Services.AddHttpClient("OfficerApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:OfficerApi"]!));
builder.Services.AddHttpClient("AdminApi", c => c.BaseAddress = new Uri(builder.Configuration["Services:AdminApi"]!));
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.Run();