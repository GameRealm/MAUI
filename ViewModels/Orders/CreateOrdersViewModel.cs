using System.Collections.ObjectModel;
using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;
namespace Laboratory_7_.ViewModels.Orders;

public class CreateOrdersViewModel : BaseViewModel
{
    private readonly IOrdersService _ordersService;
    private readonly IPizzaService _pizzasService;
    private readonly ICustomerService _customersService;

    public ObservableCollection<Customer> Customers { get; } = new();
    public ObservableCollection<Pizza> Pizzas { get; } = new();
    public ObservableCollection<OrderItem> OrderItems { get; } = new();

    public Customer? SelectedCustomer { get; set; }
    public decimal Price { get; set; }

    private Pizza? _selectedPizza;
    public Pizza? SelectedPizza
    {
        get => _selectedPizza;
        set
        {
            _selectedPizza = value;
            Price = value?.Price ?? 0;   
            OnPropertyChanged(nameof(SelectedPizza));
            OnPropertyChanged(nameof(Price));
        }
    }

    public int Quantity { get; set; }
    public decimal Discount { get; set; }

    public ICommand AddItemCommand { get; }
    public ICommand SaveCommand { get; }

    public CreateOrdersViewModel(IOrdersService ordersService,IPizzaService pizzasService,ICustomerService customersService)
    {
        _ordersService = ordersService;
        _pizzasService = pizzasService;
        _customersService = customersService;

        AddItemCommand = new Command(OnAddItem);
        SaveCommand = new Command(async () => await OnSave());
    }

    public async Task LoadData()
    {
        Customers.Clear();
        foreach (var c in await _customersService.GetAllAsync())
            Customers.Add(c);

        Pizzas.Clear();
        foreach (var p in await _pizzasService.GetAllAsync())
            Pizzas.Add(p);
    }

    private void OnAddItem()
    {
        if (SelectedPizza == null || Quantity <= 0) return;

        var item = new OrderItem
        {
            PizzaId = SelectedPizza.PizzaId,
            Pizza = SelectedPizza,  
            Quantity = Quantity,
            Price = SelectedPizza.Price,
            Discount = Discount
        };

        OrderItems.Add(item);

        Quantity = 0;
        Discount = 0;
        SelectedPizza = null;

        OnPropertyChanged(nameof(OrderItems));
        OnPropertyChanged(nameof(Quantity));
        OnPropertyChanged(nameof(Discount));
        OnPropertyChanged(nameof(SelectedPizza));
    }

    private async Task OnSave()
    {
        if (SelectedCustomer == null)
        {
            await Shell.Current.DisplayAlert("Помилка", "Оберіть клієнта", "OK");
            return;
        }

        if (!OrderItems.Any())
        {
            await Shell.Current.DisplayAlert("Помилка", "Додайте хоча б одну позицію", "OK");
            return;
        }

        var order = new Order
        {
            CustomerId = SelectedCustomer!.CustomerId,
            OrderDate = DateTime.Now,
            OrderItems = OrderItems.Select(i => new OrderItem
            {
                PizzaId = i.PizzaId,
                Quantity = i.Quantity,
                Price = i.Price,
                Discount = i.Discount
            }).ToList()
        };

        try
        {
            await _ordersService.CreateAsync(order);
            await Shell.Current.GoToAsync(".."); 
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Помилка", $"Не вдалося зберегти замовлення: {ex.Message}", "OK");
        }
    }
}