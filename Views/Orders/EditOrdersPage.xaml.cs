using Laboratory_7_.ViewModels.Orders;

namespace Laboratory_7_.Views.Orders
{
    public partial class EditOrdersPage : ContentPage
    {
        private readonly EditOrdersViewModel _vm;

        public EditOrdersPage(EditOrdersViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
            _vm = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.LoadOrder(); 
        }
    }
}