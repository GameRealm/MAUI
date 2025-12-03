using Laboratory_7_.ViewModels.Orders;
namespace Laboratory_7_.Views.Orders;

public partial class CreateOrdersPage : ContentPage
{
    private readonly CreateOrdersViewModel _vm;

    public CreateOrdersPage(CreateOrdersViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadData(); 
    }
}