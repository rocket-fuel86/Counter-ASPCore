namespace HW2.Middlewares
{
    public class FromTwentyToHundredMiddleware
    {
        private readonly RequestDelegate _next;
        
        public FromTwentyToHundredMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.ContentType = "text/plain; charset=utf-8";

            string? token = context.Request.Query["number"];
            if (int.TryParse(token, out int fullNumber))
            {
                int number = Math.Abs(fullNumber) % 100;

                if (number >= 20 && number <= 99)
                {
                    string[] tens = { "двадцять", "тридцять", "сорок", "п'ятдесят", "шістдесят", "сімдесят", "вісімдесят", "дев'яносто" };
                    int remainder = number % 10;
                    string result = tens[number / 10 - 2];

                    if (remainder > 0)
                    {
                        await _next(context);
                        string? ones = context.Session.GetString("number");
                        result += $" {ones}";
                    }

                    if (Math.Abs(fullNumber) < 100)
                    {
                        string sign = context.Session.GetString("prefix") ?? "";
                        await context.Response.WriteAsync($"Ваше число - {sign}{result}");
                        return;
                    }
                    else
                        context.Session.SetString("number", result);
                    return;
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
