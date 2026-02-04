namespace HW2.Middlewares
{
    public class FromTwentyToHundredThousandsMiddleware
    {
        private readonly RequestDelegate _next;

        public FromTwentyToHundredThousandsMiddleware(RequestDelegate next)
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

                if (number < 20_000)
                {
                    await _next(context);
                    return;
                }

                string[] thousands = { "двадцять", "тридцять", "сорок", "п'ятдесят", "шістдесят", "сімдесят", "вісімдесят", "дев'яносто" };

                int thousandsPart = number / 1000; // 10..99 для 10k–99k, 100 для 100k
                int tens = thousandsPart / 10; // 1..9

                if (tens < 2)
                {
                    // 10–19 тисяч — має оброблятися в FromElevenToNineteenThousandsMiddleware
                    await _next(context);
                    return;
                }

                string thousandsResult = thousands[tens - 2];

                int units = thousandsPart % 10;
                string unitsResult = "";
                if (units > 0)
                {
                    string[] unitsArr = { "одна", "дві", "три", "чотири", "п'ять", "шість", "сім", "вісім", "дев'ять" };
                    unitsResult = " " + unitsArr[units - 1];
                }

                string result = thousandsResult + unitsResult + " тисяч";

                if (number % 1000 == 0)
                {
                    string signTemp = context.Session.GetString("prefix") ?? "";

                    await context.Response.WriteAsync("Ваше число - " + signTemp + result);
                    return;
                }

                await _next(context);
                var sign = context.Session.GetString("prefix") ?? "";
                string rest = context.Session.GetString("number") ?? "";
                string finalResult = string.IsNullOrWhiteSpace(rest)
                    ? result.Trim()
                    : $"{result} {rest}".Trim();

                await context.Response.WriteAsync("Ваше число - " + sign + finalResult);
                return;
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsync(ex.Message);
            }
        }
    }
}