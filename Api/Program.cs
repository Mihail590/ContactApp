var builder = WebApplication.CreateBuilder(args);
builder.Services.AddServiceCollection(builder.Configuration);
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();
app.Services.AddCustomService(builder.Configuration);
app.MapControllers();
app.UseCors("CorsPolisy");

app.Run();