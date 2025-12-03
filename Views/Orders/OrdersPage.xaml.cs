using Laboratory_7_.ViewModels.Orders;
namespace Laboratory_7_.Views.Orders;

public partial class OrdersPage : ContentPage
{
    private readonly OrdersViewModel _vm;

    public OrdersPage(OrdersViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadOrders();
    }
    private async void OnCreateOrderClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("create-order");
    }

    private async void OnEditOrderClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Guid id)
        {
            await Shell.Current.GoToAsync($"edit-order?orderId={id.ToString()}");
        }
    }

    private async void OnViewOrderClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Guid id)
        {

            await Shell.Current.GoToAsync($"order-details?orderId={id.ToString()}");
        }
    }

    private async void OnDeleteOrderClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Guid id)
        {
            bool confirm = await DisplayAlert("Підтвердження", "Видалити замовлення?", "Так", "Ні");
            if (confirm)
            {
                await _vm.OnDelete(id);
            }
        }
    }
}