var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("Welcome Asp.net core use1 \n");
    await next(context);
    await context.Response.WriteAsync("Welcome Asp.net core use1 qwertyuiop \n");
});
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("Welcome Asp.net core use2 \n");
    await next(context);
    await context.Response.WriteAsync("Welcome Asp.net core use2 dsfghjkl;\n");
});
app.Run(async (context) =>
{
    await context.Response.WriteAsync("Welcome Asp.net core1\n");
});
app.Run(async (context) =>
{
    await context.Response.WriteAsync("Welcome Asp.net core2");
});
app.Run();
