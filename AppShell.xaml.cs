namespace Laboratory_7_;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("create-pizza", typeof(Laboratory_7_.Views.Pizzas.CreatePizzaPage));
        Routing.RegisterRoute("edit-pizza", typeof(Laboratory_7_.Views.Pizzas.EditPizzaPage));

        Routing.RegisterRoute("create-customer", typeof(Laboratory_7_.Views.Customers.CreateCustomerPage));
        Routing.RegisterRoute("edit-customer", typeof(Laboratory_7_.Views.Customers.EditCustomerPage));

        Routing.RegisterRoute("create-order", typeof(Laboratory_7_.Views.Orders.CreateOrdersPage));
        Routing.RegisterRoute("edit-order", typeof(Laboratory_7_.Views.Orders.EditOrdersPage));
        Routing.RegisterRoute("order-details", typeof(Laboratory_7_.Views.Orders.ViewDetailsOrdersPage));
    }
}