using System.Collections.ObjectModel;
using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;

namespace Laboratory_7_.ViewModels.Customers
{
    public class CustomersViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;
        public ObservableCollection<Customer> Customers { get; } = new();
        public ICommand CreateCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public bool IsEmpty => Customers.Count == 0;

        public CustomersViewModel(ICustomerService customerService)
        {
            _customerService = customerService;

            CreateCommand = new Command(async () => await OnCreate());
            EditCommand = new Command<Guid>(async id => await OnEdit(id));
            DeleteCommand = new Command<Guid>(async id => await OnDelete(id));
        }

        public async Task OnAppearing()
        {
            Customers.Clear();
            var list = await _customerService.GetAllAsync();
            foreach (var c in list)
                Customers.Add(c);

            OnPropertyChanged(nameof(IsEmpty));
        }

        private async Task OnCreate() => await Shell.Current.GoToAsync("create-customer");
        
        private async Task OnEdit(Guid id) => await Shell.Current.GoToAsync($"edit-customer?customerId={id}");
        
        private async Task OnDelete(Guid id)
        {
            bool confirm = await App.Current.MainPage.DisplayAlert("Підтвердження", "Видалити клієнта?", "Так", "Ні");
            if (confirm)
            {
                await _customerService.DeleteAsync(id);
                await OnAppearing(); 
            }
        }
    }
}