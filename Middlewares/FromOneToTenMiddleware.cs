namespace HW2.Middlewares
{
    public class FromOneToTenMiddleware
    {
        private readonly RequestDelegate _next;

        public FromOneToTenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.ContentType = "text/plain; charset=utf-8";

            string? token = context.Request.Query["number"];

            string[] ones =
            {
                "один", "два", "три", "чотири", "п'ять",
                "шість", "сім", "вісім", "дев'ять"
            };

            if (int.TryParse(token, out int number))
            {
                number = Math.Abs(number);
                int temp = number % 100;

                if (number == 10)
                {
                    string sign = context.Session.GetString("prefix") ?? "";
                    await context.Response.WriteAsync($"Ваше число — {sign}десять");
                    return;
                }

                if (number >= 1 && number <= 9)
                {
                    string sign = context.Session.GetString("prefix") ?? "";
                    string result = $"Ваше число — {sign}{ones[number - 1]}";
                    await context.Response.WriteAsync(result);
                    return;
                }

                if (temp >= 11 && temp <= 19)
                {
                    await _next(context);
                    return;
                }

                context.Session.SetString("number", number % 10 > 0 ? ones[number % 10 - 1] : string.Empty);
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
