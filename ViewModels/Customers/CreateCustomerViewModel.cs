using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;

namespace Laboratory_7_.ViewModels.Customers
{
    public class CreateCustomerViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;

        public Customer Customer { get; set; } = new();

        public ICommand SaveCommand { get; }

        public CreateCustomerViewModel(ICustomerService customerService)
        {
            _customerService = customerService;
            SaveCommand = new Command(async () => await OnSave());
        }
    
        private async Task OnSave()
        {
            await _customerService.CreateAsync(Customer);
            await Shell.Current.GoToAsync("..");
        }
    }
}