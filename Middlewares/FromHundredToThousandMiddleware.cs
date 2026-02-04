namespace HW2.Middlewares
{
    public class FromHundredToThousandMiddleware
    {
        private readonly RequestDelegate _next;

        public FromHundredToThousandMiddleware(RequestDelegate next)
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

                string[] hundreds =
                {
                    "сто", "двісті", "триста", "чотириста",
                    "п'ятсот", "шістсот", "сімсот", "вісімсот", "дев'ятсот"
                };

                string? result = string.Empty;

                if (number < 100)
                {
                    await _next(context);
                }
                else if (number > 1000)
                {
                    number %= 1000;

                    if (number % 100 == 0)
                        context.Session.SetString("number", hundreds[number / 100 - 1]);
                    else if (number / 100 != 0)
                    {
                        await _next(context);
                        result = context.Session.GetString("number");

                        context.Session.SetString("number", hundreds[number / 100 - 1] + " " + result);
                    }
                    else
                    {
                        await _next(context);
                        result = context.Session.GetString("number");
                        context.Session.SetString("number", result);
                    }
                }
                else
                {
                    if (number % 100 == 0)
                    {
                        string sign = context.Session.GetString("prefix") ?? "";
                        await context.Response.WriteAsync("Ваше число - " + sign + hundreds[number / 100 - 1]);
                        return;
                    }
                    else
                    {
                        string sign = context.Session.GetString("prefix") ?? "";
                        await _next(context);
                        result = context.Session.GetString("number");
                        await context.Response.WriteAsync("Ваше число - " + sign + hundreds[number / 100 - 1] + " " + result);
                        return;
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
