using Laboratory_7_.ViewModels;
using Laboratory_7_.Services;
using Laboratory_7.Models;
namespace Laboratory_7_.Views.Pizzas;
public partial class PizzasPage : ContentPage
{
    private PizzasViewModel _vm;

    public PizzasPage(PizzasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadPizzasAsync();
    }

    private async void AddPizza_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("create-pizza");
    }
    private async void EditPizza_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is Pizza pizza)
        {
            await Shell.Current.GoToAsync($"edit-pizza?pizzaId={pizza.PizzaId}");
        }
    }
}
