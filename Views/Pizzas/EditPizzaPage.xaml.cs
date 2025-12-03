namespace Laboratory_7_.Views.Pizzas;

public partial class EditPizzaPage : ContentPage
{
    public EditPizzaPage(EditPizzaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
