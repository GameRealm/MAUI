using System.Collections.ObjectModel;
using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;
namespace Laboratory_7_.ViewModels.Orders;

public class OrdersViewModel : BaseViewModel
{
    private readonly IOrdersService _ordersService;

    public ObservableCollection<Order> Orders { get; } = new();
    public bool IsEmpty => Orders.Count == 0;

    public ICommand CreateCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand ViewCommand { get; }
    public ICommand DeleteCommand { get; }

    public OrdersViewModel(IOrdersService ordersService)
    {
        _ordersService = ordersService;

        CreateCommand = new Command(async () => await OnCreate());
        EditCommand = new Command<Guid>(async id => await OnEdit(id));
        ViewCommand = new Command<Guid>(async id => await OnView(id));
        DeleteCommand = new Command<Guid>(async id => await OnDelete(id));
    }

    public async Task LoadOrders()
    {
        Orders.Clear();
        var orders = await _ordersService.GetAllAsync();

        foreach (var order in orders)
            Orders.Add(order);

        OnPropertyChanged(nameof(Orders));
    }

    private async Task OnCreate() => await Shell.Current.GoToAsync("create-order");

    private async Task OnEdit(Guid id) => await Shell.Current.GoToAsync($"edit-order?orderId={id}");

    private async Task OnView(Guid id) => await Shell.Current.GoToAsync($"order-details?orderId={id}");

    public async Task OnDelete(Guid id)
    {
        await _ordersService.DeleteAsync(id);
        await LoadOrders(); 
        
    }
}