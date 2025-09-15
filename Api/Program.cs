var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddSingleton<ContactStorage>();

builder.Services.AddCors(opt =>
opt.AddPolicy("CorsPolisy", polisy =>
{
    polisy.AllowAnyMethod()
    .AllowAnyHeader()
    .WithOrigins(args[0]);
})
);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.UseCors("CorsPolisy");

app.Run();