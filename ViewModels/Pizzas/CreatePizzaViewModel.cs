using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;

public class CreatePizzaViewModel : BaseViewModel
{
    private readonly IPizzaService _service;
    public Pizza Pizza { get; set; } = new();
    public ICommand SaveCommand { get; }

    public CreatePizzaViewModel(IPizzaService service)
    {
        _service = service;
        SaveCommand = new Command(async () => await Save());
    }

    private async Task Save()
    {
        await _service.CreateAsync(Pizza);

        await Shell.Current.GoToAsync("..");
    }
}