using HW2.Middlewares;

namespace HW2.Extensions
{
    public static class FromOneToTenThousandsExtensions
    {
        public static IApplicationBuilder UseFromOneToTenThousands(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<FromOneToTenThousandsMiddleware>();
        }
    }
}
