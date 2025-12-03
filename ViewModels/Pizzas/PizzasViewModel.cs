using System.Collections.ObjectModel;
using System.Windows.Input;
using Laboratory_7.Models;
using Laboratory_7_.Services;

namespace Laboratory_7_.ViewModels
{
    public class PizzasViewModel : BaseViewModel
    {
        private readonly IPizzaService _pizzaService;

        public ObservableCollection<Pizza> Pizzas { get; } = new();

        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public PizzasViewModel(IPizzaService pizzaService)
        {
            _pizzaService = pizzaService;

            EditCommand = new Command<Guid>(OnEdit);
            DeleteCommand = new Command<Guid>(OnDelete);
        }

        public async Task LoadPizzasAsync()
        {
            var pizzas = await _pizzaService.GetAllAsync();
            Pizzas.Clear();
            foreach (var pizza in pizzas)
                Pizzas.Add(pizza);
        }

        private async void OnEdit(Guid pizzaId)
        {
            await Shell.Current.GoToAsync($"edit-pizza?pizzaId={pizzaId}");
        }

        private async void OnDelete(Guid pizzaId)
        {
            await _pizzaService.DeleteAsync(pizzaId);
            await LoadPizzasAsync();
        }
    }
}