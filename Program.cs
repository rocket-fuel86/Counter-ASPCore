using HW2.Extensions;

namespace HW2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            }); 

            var app = builder.Build();

            app.UseSession();

            app.UseZeroOrNegative();
            app.UseFromTwentyToHundredThousands();
            app.UseFromElevenToNineteenThousands();
            app.UseFromOneToTenThousands();
            app.UseFromHundredToThousand();
            app.UseFromTwentyToHundred();
            app.UseFromElevenToNineteen();
            app.UseFromOneToTen();

            app.Run();
        }
    }
}