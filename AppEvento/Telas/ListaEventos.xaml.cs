using AppEvento.Models;

namespace AppEvento.Telas;

public partial class ListaEventos : ContentPage
{
    public ListaEventos()
    {
        InitializeComponent();
        try
        {
            var app = (App)Application.Current;
            if (pck_tipo != null && app?.TipoEscolhido != null)
            {
                pck_tipo.Text = app.TipoEscolhido;
            }
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "Ok");
        }
    }
    private void Button_Clicked_1(object sender, EventArgs e)
    {
        try
        {
            Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "Ok");
        }
    }
}