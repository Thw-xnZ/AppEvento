using AppEvento.Models;

namespace AppEvento.Telas;

public partial class TelaInicio : ContentPage
{
    App PripiedadesApp;

    public TelaInicio()
    {
        InitializeComponent();

        PripiedadesApp = (App)Application.Current;

        pck_tipo.ItemsSource = PripiedadesApp.result_Periodo;

        dtp_checkin.MinimumDate = DateTime.Now;
        dtp_checkout.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dtp_checkout.MinimumDate = dtp_checkin.Date.AddDays(1);
        dtp_checkout.MaximumDate = dtp_checkin.Date.AddMonths(1);
    }
    private void dtp_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_checkin = elemento.Date;

        dtp_checkout.MinimumDate = data_selecionada_checkin.AddDays(1);
        dtp_checkout.MaximumDate = data_selecionada_checkin.AddMonths(1);
    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        try
        {
            var TipoEscolhido = pck_tipo.SelectedItem as Periodo;

            if (TipoEscolhido == null)
                throw new Exception("Por favor, selecione o tipo do Evento antes de continuar.");

            ((App)Application.Current).TipoEscolhido = TipoEscolhido.Tipo;
            Evento l = new Evento()
            {
                Tipo = TipoEscolhido,

                QntPessoas = Convert.ToInt32(stp_pessoas),
                DataInicio = dtp_checkin.Date,
                DataFim = dtp_checkout.Date,
            };

            await Navigation.PushAsync(new ListaEventos()
            {
                BindingContext = l
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Ok");
        }
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Sobre());
    }
}