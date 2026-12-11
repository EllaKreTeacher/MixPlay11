var builder = WebApplication.CreateBuilder(args);

// The API answers requests with data (JSON). Each controller is a class in the Controllers folder.
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
