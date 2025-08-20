using SquadApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddPolicy("any",
    p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// Choose provider
var useMock = (Environment.GetEnvironmentVariable("USE_MOCK_PROVIDER") ?? "true")
                .Equals("true", StringComparison.OrdinalIgnoreCase);
if (useMock)
    builder.Services.AddSingleton<ISquadProvider, StaticMockProvider>();
else
    builder.Services.AddHttpClient<ISquadProvider, ApiFootballProvider>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseCors("any");
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
