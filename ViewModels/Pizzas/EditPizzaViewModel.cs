using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;

[QueryProperty(nameof(PizzaIdStr), "pizzaId")]
public class EditPizzaViewModel : BaseViewModel
{
    private readonly IPizzaService _pizzaService;

    public Pizza? Pizza { get; private set; }  
    public Guid PizzaId { get; set; }
    public ICommand SaveCommand { get; }

    public EditPizzaViewModel(IPizzaService pizzaService)
    {
        _pizzaService = pizzaService;
        SaveCommand = new Command(OnSave);
    }

    public string PizzaIdStr
    {
        set
        {
            if (Guid.TryParse(value, out var id))
            {
                PizzaId = id;
                LoadPizza(id);
            }
        }
    }

    private async void LoadPizza(Guid id)
    {
        var loadedPizza = await _pizzaService.GetByIdAsync(id);
        if (loadedPizza != null)
        {
            Pizza = loadedPizza;
            OnPropertyChanged(nameof(Pizza));
        }
        else
        {
            await Shell.Current.DisplayAlert("Помилка", "Піца не знайдена", "OK");
        }
    }

    private async void OnSave()
    {
        if (Pizza == null)
        {
            await Shell.Current.DisplayAlert("Помилка", "Піца не завантажена", "OK");
            return;
        }

        await _pizzaService.UpdateAsync(Pizza);
        await Shell.Current.GoToAsync("..");
    }
}