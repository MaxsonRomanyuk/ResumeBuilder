var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<ResumeService>();
builder.Services.AddScoped<PdfService>();

// Настройка CORS (имя политики должно совпадать!)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
        policy.WithOrigins(
                "https://localhost:7256", // HTTPS фронтенда
                "http://localhost:5057"   // HTTP фронтенда
            )
            .AllowAnyHeader()
            .AllowAnyMethod());
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting(); // Добавлено!
app.UseCors("AllowBlazor"); // Имя исправлено!

app.UseAuthorization();

app.MapControllers();

app.Run();
