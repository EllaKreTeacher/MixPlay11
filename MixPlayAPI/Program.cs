using DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// The connection string is in appsettings.json (or, better, in User Secrets — so the password
// does not go to GitHub). It already includes the database name: mixplay11.
string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (connectionString == null)
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
}

// One object of each DAL class for the whole server: they keep no data that changes
builder.Services.AddSingleton(new UserDB(connectionString));
builder.Services.AddSingleton(new SongDB(connectionString));
builder.Services.AddSingleton(new CommentDB(connectionString));

var app = builder.Build();

app.MapControllers();

app.Run();
