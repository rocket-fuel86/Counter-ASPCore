using HW2.Middlewares;

namespace HW2.Extensions
{
    public static class ZeroOrNegativeExtensions
    {
        public static IApplicationBuilder UseZeroOrNegative(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ZeroOrNegativeMiddleware>();
        }
    }
}
