using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ── Middleware pipeline (order matters) ──────────────────────────────────────
// 1. Error handling — outermost so it catches exceptions from every layer below
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication — reject unauthorized requests before any business logic runs
app.UseMiddleware<AuthenticationMiddleware>();

// 3. Logging — innermost custom middleware; captures the final status code
//    (after auth may have set 401) and measures true end-to-end latency
app.UseMiddleware<LoggingMiddleware>();
// ─────────────────────────────────────────────────────────────────────────────

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

app.Run();
