using AppEvento.Models;

namespace AppEvento.Telas;

public partial class ListaEventos : ContentPage
{
    public ListaEventos()
    {
        InitializeComponent();
    }
    
    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "Ok");
        }
    }

    public async void Button_Clicked(object sender, EventArgs e)
    {
    }
}