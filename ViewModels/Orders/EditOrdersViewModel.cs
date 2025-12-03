using System.Collections.ObjectModel;
using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;

namespace Laboratory_7_.ViewModels.Orders
{
    [QueryProperty(nameof(OrderIdString), "orderId")]
    public class EditOrdersViewModel : BaseViewModel
    {
        private readonly IOrdersService _ordersService;
        private readonly IPizzaService _pizzasService;

        public string OrderIdString { get; set; } = string.Empty;
        public Guid OrderId => Guid.TryParse(OrderIdString, out var id) ? id : Guid.Empty;

        public Customer? SelectedCustomer { get; set; }
        public string CustomerFullName => SelectedCustomer != null
            ? $"{SelectedCustomer.Surname} {SelectedCustomer.Name}"
            : string.Empty;

        public ObservableCollection<Pizza> Pizzas { get; } = new();
        public ObservableCollection<OrderItem> OrderItems { get; } = new();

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
        public decimal Price { get; set; }

        public ICommand AddItemCommand { get; }
        public ICommand RemoveItemCommand { get; }
        public ICommand SaveCommand { get; }

        public EditOrdersViewModel(IOrdersService ordersService, IPizzaService pizzasService)
        {
            _ordersService = ordersService;
            _pizzasService = pizzasService;

            AddItemCommand = new Command(OnAddItem);
            RemoveItemCommand = new Command<OrderItem>(OnRemoveItem);
            SaveCommand = new Command(async () => await OnSave());
        }

        public async Task LoadOrder()
        {
            var order = await _ordersService.GetByIdAsync(OrderId);
            if (order == null) return;

            SelectedCustomer = order.Customer;
            OnPropertyChanged(nameof(SelectedCustomer));
            OnPropertyChanged(nameof(CustomerFullName));

            OrderItems.Clear();
            foreach (var item in order.OrderItems)
                OrderItems.Add(item);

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
            Price = 0;

            OnPropertyChanged(nameof(OrderItems));
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(Discount));
            OnPropertyChanged(nameof(SelectedPizza));
            OnPropertyChanged(nameof(Price));
        }

        private void OnRemoveItem(OrderItem item)
        {
            if (OrderItems.Contains(item))
                OrderItems.Remove(item);
        }

        private async Task OnSave()
        {
            if (SelectedCustomer == null)
            {
                await Shell.Current.DisplayAlert("Помилка", "Клієнт не знайдений", "OK");
                return;
            }

            var order = new Order
            {
                OrderId = OrderId,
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
                await _ordersService.UpdateAsync(order);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Помилка", $"Не вдалося зберегти замовлення: {ex.Message}", "OK");
            }
        }
    }
}