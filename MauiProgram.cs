using Laboratory_7.Data;
using Laboratory_7_.Services;
using Laboratory_7_.ViewModels;
using Laboratory_7_.ViewModels.Customers;
using Laboratory_7_.ViewModels.Orders;
using Laboratory_7_.Views.Customers;
using Laboratory_7_.Views.Orders;
using Laboratory_7_.Views.Pizzas;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
namespace Laboratory_7_;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
               {
                   fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                   fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
               });

        builder.Configuration.AddJsonFile("config.json", optional: false, reloadOnChange: true);
        builder.Services.AddDatabase(builder.Configuration);

        builder.Services.AddSingleton<IPizzaService, PizzaService>();
        builder.Services.AddTransient<PizzasViewModel>();
        builder.Services.AddTransient<PizzasPage>();
        builder.Services.AddTransient<CreatePizzaViewModel>();
        builder.Services.AddTransient<CreatePizzaPage>();
        builder.Services.AddTransient<EditPizzaViewModel>();
        builder.Services.AddTransient<EditPizzaPage>();

        builder.Services.AddSingleton<ICustomerService, CustomerService>();
        builder.Services.AddTransient<CustomersViewModel>();
        builder.Services.AddTransient<CustomersPage>();
        builder.Services.AddTransient<CreateCustomerViewModel>();
        builder.Services.AddTransient<CreateCustomerPage>();
        builder.Services.AddTransient<EditCustomerViewModel>();
        builder.Services.AddTransient<EditCustomerPage>();

        builder.Services.AddTransient<IOrdersService, OrdersService>();
        builder.Services.AddTransient<OrdersViewModel>();
        builder.Services.AddTransient<OrdersPage>();
        builder.Services.AddTransient<CreateOrdersViewModel>();
        builder.Services.AddTransient<CreateOrdersPage>();
        builder.Services.AddTransient<EditOrdersViewModel>();
        builder.Services.AddTransient<EditOrdersPage>();
        builder.Services.AddTransient<ViewDetailsOrdersViewModel>();
        builder.Services.AddTransient<ViewDetailsOrdersPage>();

        builder.Services.AddTransient<IOrderItemsService, OrderItemsService>();
        builder.Services.AddTransient<ViewDetailsOrdersViewModel>();
        builder.Services.AddTransient<ViewDetailsOrdersPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}