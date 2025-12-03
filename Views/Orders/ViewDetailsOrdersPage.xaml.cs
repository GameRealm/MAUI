using Laboratory_7_.ViewModels.Orders;

namespace Laboratory_7_.Views.Orders
{
    public partial class ViewDetailsOrdersPage : ContentPage
    {
        private readonly ViewDetailsOrdersViewModel _vm;

        public ViewDetailsOrdersPage(ViewDetailsOrdersViewModel vm)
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