using System.Text;
using TruePractice.substractMiddleWare;
using TruePractice.MultiplicationMiddleWare;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Console.WriteLine("Inicio el programa");
app.Use(async (HttpContext context, RequestDelegate next)=>
{
    Console.WriteLine("Inicio del middleware");
    if (context.Request.Query.ContainsKey("number1") &&
    context.Request.Query.ContainsKey("number2"))
    {
        string numero1 = context.Request.Query["number1"].ToString();  
        string numero2 = context.Request.Query["number2"].ToString();
        if(int.TryParse(numero1, out int n1) && int.TryParse(numero2, out int n2))
        {
            int suma = n1 + n2;
            context.Items["suma"] = suma;
            Console.WriteLine("Termino la suma correctamente");
        }
    }
    await next(context); 
});

app.UseMiddleware<substractMiddleWare>();

app.UseMultiplicationMiddleWare();

app.Run(async (HttpContext context) =>
{
    var resultados = new StringBuilder();
    if(context.Items.ContainsKey("suma"))
        resultados.AppendLine($"Suma: {context.Items["suma"]}");
    if(context.Items.ContainsKey("substraction"))
        resultados.AppendLine($"Resta: {context.Items["substraction"]}");
    if(context.Items.ContainsKey("multiplication"))
        resultados.AppendLine($"Multiplicacion: {context.Items["multiplication"]}");

    context.Response.ContentType = "text/plain";
    await context.Response.WriteAsync(resultados.ToString());
});

app.Run();