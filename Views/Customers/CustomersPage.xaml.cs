using Laboratory_7.Models;
using Laboratory_7_.ViewModels.Customers;
namespace Laboratory_7_.Views.Customers
{
    public partial class CustomersPage : ContentPage
    {
        public CustomersPage(CustomersViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is CustomersViewModel vm)
                await vm.OnAppearing();
        }

        private async void OnCreateCustomerClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("create-customer");
        }

        private async void OnEditCustomerClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is Customer customer)
            {
                await Shell.Current.GoToAsync($"edit-customer?customerId={customer.CustomerId.ToString()}");
            }
        }
    }
}