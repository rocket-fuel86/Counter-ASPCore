namespace HW2.Middlewares
{
    public class ZeroOrNegativeMiddleware
    {
        private readonly RequestDelegate _next;

        public ZeroOrNegativeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.ContentType = "text/plain; charset=utf-8";

            string? token = context.Request.Query["number"];

            if (int.TryParse(token, out int number))
            {
                if (number == 0)
                {
                    await context.Response.WriteAsync("Ваше число - нуль");
                    return;
                }

                if (number < 0)
                {
                    context.Session.SetString("prefix", "мінус ");
                }

                context.Session.SetInt32("number", number);
            }
            else if (!string.IsNullOrEmpty(token))
            {
                await context.Response.WriteAsync("Некоректний параметр!");
                return;
            }
            await _next(context);
        }
    }
}
