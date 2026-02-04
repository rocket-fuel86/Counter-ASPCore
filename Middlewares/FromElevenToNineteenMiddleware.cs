namespace HW2.Middlewares
{
    public class FromElevenToNineteenMiddleware
    {
        private readonly RequestDelegate _next;

        public FromElevenToNineteenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.ContentType = "text/plain; charset=utf-8";

            string? token = context.Request.Query["number"];

            if (int.TryParse(token, out int number))
            {
                number = Math.Abs(number);

                int temp = number % 100;

                if (temp >= 11 && temp <= 19)
                {
                    string[] teens =
                    {
                        "одинадцять", "дванадцять", "тринадцять", "чотирнадцять",
                        "п'ятнадцять", "шістнадцять", "сімнадцять", "вісімнадцять", "дев'ятнадцять"
                    };

                    string result = teens[temp - 11];
                    
                    if (number >= 11 && number <= 19)
                    {
                        string sign = context.Session.GetString("prefix") ?? "";
                        await context.Response.WriteAsync($"Ваше число — {sign}{result}");
                        return;
                    }
                    else
                    {
                        context.Session.SetString("number", result);
                    }
                }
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