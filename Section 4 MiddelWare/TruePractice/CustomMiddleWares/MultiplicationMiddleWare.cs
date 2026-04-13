using System;

namespace TruePractice.MultiplicationMiddleWare
{
    public class MultiplicationMiddleWare
    {
        private readonly RequestDelegate _next;
        
        public MultiplicationMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync (HttpContext context)
        {
            if(context.Request.Query.ContainsKey("number1") && context.Request.Query.ContainsKey("number2"))
            {
                string numero1 = context.Request.Query["number1"].ToString();
                string numero2 = context.Request.Query["number2"].ToString();
                if(int.TryParse(numero1, out int n1) && int.TryParse(numero2, out int n2))
                {
                    int multiplicationResult = n1 * n2;
                    context.Items["multiplication"] = multiplicationResult;
                }

            }

            await _next(context);
        }
    }

    public static class MultiplicationMiddleWareExtension
    {
        public static IApplicationBuilder UseMultiplicationMiddleWare(this IApplicationBuilder app)
        {
            return app.UseMiddleware<MultiplicationMiddleWare>();
        }
    }
    
}