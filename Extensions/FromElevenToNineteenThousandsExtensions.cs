using HW2.Middlewares;

namespace HW2.Extensions
{
    public static class FromElevenToNineteenThousandsExtensions
    {
        public static IApplicationBuilder UseFromElevenToNineteenThousands(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<FromElevenToNineteenThousandsMiddleware>();
        }
    }
}
