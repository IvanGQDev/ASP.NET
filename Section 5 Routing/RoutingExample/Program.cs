using RoutingExample.CustomConstraints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRouting(options =>
{
    options.ConstraintMap.Add("months", typeof(MonthsCustomConstraint));
});
var app = builder.Build();

//Routing is automatically enabled.
//No need for app.UseRouting() anymore

//Endpoints are defined directly on the "app"
app.Map("/", async (context) =>
{
    await context.Response.WriteAsync("First Route");
});

app.Map("/files/{filename}.{extension}", async (context) =>
{
    string? filename = Convert.ToString(context.Request.RouteValues["filename"]);
    string? extension = Convert.ToString(context.Request.RouteValues["extension"]);
    await context.Response.WriteAsync($"Second Route {extension} File ");
});

app.Map("/employee/profile/{employeeName:minlength(3):maxlength(10)=scott}", async (context) =>
{
    string? employeeName = Convert.ToString(context.Request.RouteValues["employeeName"]);
    await context.Response.WriteAsync($"Name {employeeName} employed");
});

app.Map("/products/details/{id:int?}", async (context) =>
{
    if (context.Request.RouteValues["id"] != null)
    {
        int id = Convert.ToInt32(context.Request.RouteValues["id"]);
        await context.Response.WriteAsync($"Product details - {id}");
    }
    else
    {
        await context.Response.WriteAsync($"Product details - id is not supplied");
    }
});

app.Map("sales-report/{year:int:min(1900)}/{month:months}", async context =>
{
   int year = Convert.ToInt32(context.Request.RouteValues["year"]);
   string? month = Convert.ToString(context.Request.RouteValues["month"]);

   await context.Response.WriteAsync($"Sales report - {year} - {month}");
});

app.Map("/daily-digest-report/{reportdate:datetime}", async (context) =>
{
    DateTime reportDate = Convert.ToDateTime(context.Request.RouteValues["reportdate"]);
    await context.Response.WriteAsync($"Reported Dat: {reportDate}");
});

app.Map("/cities/{cityid:guid}", async (context) =>
{
    Guid cityId = Guid.Parse(Convert.ToString(context.Request.RouteValues["cityid"])!);
    await context.Response.WriteAsync($"City information - {cityId}");
});

app.MapGet("map1", async (context) =>
{
    await context.Response.WriteAsync("In Map 1");
});

app.MapPost("map2", async (context) =>
{
    await context.Response.WriteAsync("In Map 2");
});

app.MapFallback(async (context) =>
    await context.Response.WriteAsync($"Request received at {context.Request.Path} is invalid")
);

app.Run();
