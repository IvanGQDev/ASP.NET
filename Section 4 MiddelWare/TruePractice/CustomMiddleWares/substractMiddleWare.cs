using System;

namespace TruePractice.substractMiddleWare
{
    public class substractMiddleWare
    {
        private readonly RequestDelegate _next;

        public substractMiddleWare(RequestDelegate next)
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
                    int substractResult = n1 - n2;
                    context.Items["substraction"] = substractResult;
                    Console.WriteLine("Termino la resta correctamente");
                }
            }
            await _next(context);
        }
    }
}