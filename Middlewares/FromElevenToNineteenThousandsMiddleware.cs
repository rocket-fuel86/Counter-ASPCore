namespace HW2.Middlewares
{
    public class FromElevenToNineteenThousandsMiddleware
    {
        private readonly RequestDelegate _next;

        public FromElevenToNineteenThousandsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.ContentType = "text/plain; charset=utf-8";

            string? token = context.Request.Query["number"];

            if (string.IsNullOrWhiteSpace(token))
            {
                await context.Response.WriteAsync("Некоректний параметр");
                return;
            }

            try
            {
                int number = Convert.ToInt32(token);
                number = Math.Abs(number);

                if (number < 11_000)
                {
                    await _next(context);
                }
                else
                {
                    int thousands = (number / 1000) % 100;

                    if (thousands >= 11 && thousands <= 19)
                    {
                        string[] teens =
                        {
                            "одинадцять", "дванадцять", "тринадцять", "чотирнадцять",
                            "п'ятнадцять", "шістнадцять", "сімнадцять", "вісімнадцять", "дев'ятнадцять"
                        };

                        string currentThousands = teens[thousands - 11];

                        context.Session.SetString("number", "");

                        await _next(context);

                        string? rest = context.Session.GetString("number");
                        string result = string.IsNullOrWhiteSpace(rest)
                            ? $"{currentThousands} тисяч"
                            : $"{currentThousands} тисяч {rest}";

                        if (number >= 11_000 && number < 20_000)
                        {
                            string sign = context.Session.GetString("prefix") ?? "";
                            await context.Response.WriteAsync("Ваше число - " + sign + result);
                            return;
                        }
                        else
                        {
                            context.Session.SetString("number", result);
                        }
                    }
                    else
                    {
                        await _next(context);
                    }
                }
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsync(ex.Message);
            }
        }
    }
}
