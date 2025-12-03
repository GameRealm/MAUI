using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Laboratory_7_.ViewModels
{
    public class MainViewModel
    {
        public ICommand OpenPizzasCommand { get; }
        public ICommand OpenCustomersCommand { get; }
        public ICommand OpenOrdersCommand { get; }

        public MainViewModel()
        {
            OpenPizzasCommand = new Command(async () => await Shell.Current.GoToAsync("//pizzas"));
            OpenCustomersCommand = new Command(async () => await Shell.Current.GoToAsync("//customers"));
            OpenOrdersCommand = new Command(async () => await Shell.Current.GoToAsync("//orders"));
        }
    }
}
