using CoffeeShopAppCA1.Services;
using CoffeeShopAppCA1.ViewModels;
using CoffeeShopAppCA1.Views;
using Microsoft.Extensions.Logging;

namespace CoffeeShopAppCA1
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // ✅ Services (shared)
            builder.Services.AddSingleton<MenuService>();
            builder.Services.AddSingleton<CartService>();

            // ✅ ViewModels
            builder.Services.AddTransient<MenuViewModel>();

            // ✅ Pages that need DI (constructor injection)
            builder.Services.AddTransient<MenuPage>();
            builder.Services.AddTransient<CartPage>();

            builder.Services.AddSingleton<CustomerService>();
            builder.Services.AddSingleton<OrderDatabase>();

            builder.Services.AddTransient<CheckoutPage>();
            builder.Services.AddTransient<HistoryPage>();




            return builder.Build();
        }
    }
}
