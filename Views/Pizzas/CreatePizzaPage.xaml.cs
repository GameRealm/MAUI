namespace Laboratory_7_.Views.Pizzas;
using Laboratory_7_.ViewModels;
using Laboratory_7_.Services;
using Laboratory_7.Models;
using System;
public partial class CreatePizzaPage : ContentPage
{
    public CreatePizzaPage(CreatePizzaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

