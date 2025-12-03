using Laboratory_7_.ViewModels.Customers;

namespace Laboratory_7_.Views.Customers
{
    public partial class EditCustomerPage : ContentPage
    {
        private readonly EditCustomerViewModel _vm;

        public EditCustomerPage(EditCustomerViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
            _vm = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.LoadCustomer(); 
        }
    }
}