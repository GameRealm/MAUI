using Laboratory_7_.ViewModels.Customers;

namespace Laboratory_7_.Views.Customers;

public partial class CreateCustomerPage : ContentPage
{
    public CreateCustomerPage(CreateCustomerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}