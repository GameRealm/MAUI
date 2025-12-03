using System.Collections.ObjectModel;
using Laboratory_7.Models;
using Laboratory_7_.Services;

namespace Laboratory_7_.ViewModels.Orders
{
    [QueryProperty(nameof(OrderIdString), "orderId")]
    public class ViewDetailsOrdersViewModel : BaseViewModel
    {
        public string OrderIdString { get; set; } = string.Empty;
        public Guid OrderId => Guid.TryParse(OrderIdString, out var id) ? id : Guid.Empty;

        private readonly IOrdersService _ordersService;
        private readonly IOrderItemsService _orderItemsService;

        public Order? Order { get; set; }
        public ObservableCollection<OrderItem> OrderItems { get; } = new();

        public string Header => Order != null
            ? $"Замовлення: {Order.Customer?.Surname} {Order.Customer?.Name}": "Завантаження...";

        public bool IsEmpty => OrderItems.Count == 0;
        public bool HasItems => OrderItems.Count > 0;

        public decimal Total => OrderItems.Sum(i => i.Price * i.Quantity * (1 - i.Discount / 100));

        public ViewDetailsOrdersViewModel(IOrdersService ordersService, IOrderItemsService orderItemsService)
        {
            _ordersService = ordersService;
            _orderItemsService = orderItemsService;
        }

        public async Task LoadOrder()
        {
            Order = await _ordersService.GetByIdAsync(OrderId);
            OnPropertyChanged(nameof(Header));

            OrderItems.Clear();
            if (Order != null)
            {
                var items = await _orderItemsService.GetByOrderAsync(OrderId);
                foreach (var item in items)
                {
                    item.ToDelete = false;
                    OrderItems.Add(new OrderItem
                    {
                        OrderId = item.OrderId,
                        PizzaId = item.PizzaId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Discount = item.Discount,
                        Pizza = item.Pizza,
                        Order = item.Order,
                    });
                }
            }

            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(HasItems));
            OnPropertyChanged(nameof(Total));
        }
    }
}