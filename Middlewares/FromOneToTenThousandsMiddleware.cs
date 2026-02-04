
namespace HW2.Middlewares
{
    public class FromOneToTenThousandsMiddleware
    {
        private readonly RequestDelegate _next;

        public FromOneToTenThousandsMiddleware(RequestDelegate next)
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

                if (number >= 20_000)
                {
                    await _next(context);
                    return;
                }

                if (number < 1000)
                {
                    await _next(context);
                }

                string[] thousands =
                {
                    "одна", "дві", "три", "чотири",
                    "п'ять", "шість", "сім", "вісім", "дев'ять", "десять"
                };

                string? result = string.Empty;

                if (number > 11_000 && number < 20_000)
                {
                    await _next(context);
                    return;
                }

                int thousandsPart = number / 1000;

                if (thousandsPart >= 1 && thousandsPart <= 10)
                {
                    await context.Response.WriteAsync(
                        "Ваше число - " + thousands[thousandsPart - 1] + " тисяч"
                    );
                    return;
                }
                else
                {
                    await _next(context);
                    string? rest = context.Session.GetString("number");
                    await context.Response.WriteAsync(
                        "Ваше число - " + thousands[thousandsPart - 1] + " тисяч " + rest
                    );
                    return;
                }
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsync(ex.Message);
            }
        }
    }
}
