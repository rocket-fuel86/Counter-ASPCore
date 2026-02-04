using HW2.Middlewares;

namespace HW2.Extensions
{
    public static class FromTwentyToHundredThousandsExtensions
    {
        public static IApplicationBuilder UseFromTwentyToHundredThousands(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<FromTwentyToHundredThousandsMiddleware>();
        }
    }
}
