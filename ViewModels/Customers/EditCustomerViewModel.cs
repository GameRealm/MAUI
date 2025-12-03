using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;
namespace Laboratory_7_.ViewModels.Customers;

[QueryProperty(nameof(CustomerIdString), "customerId")]
public class EditCustomerViewModel : BaseViewModel
{
    private readonly ICustomerService _customerService;

    public string CustomerIdString { get; set; } = string.Empty;
    public Customer Customer { get; set; } = new();
    public ICommand SaveCommand { get; }

    public EditCustomerViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
        SaveCommand = new Command(async () => await OnSave());
    }

    public async Task LoadCustomer()
    {
        if (Guid.TryParse(CustomerIdString, out var id))
        {
            var existing = await _customerService.GetByIdAsync(id);
            if (existing != null)
            {
                Customer = existing;
                OnPropertyChanged(nameof(Customer));
            }
        }
    }

    private async Task OnSave()
    {
        await _customerService.UpdateAsync(Customer);
        await Shell.Current.GoToAsync("..");
    }
}