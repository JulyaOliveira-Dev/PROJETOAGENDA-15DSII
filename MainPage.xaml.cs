using Mauiagenda15DSII.Models;

namespace Mauiagenda15DSII;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void CadastrarEvento(object sender, EventArgs e)
    {
        try
        {
            Evento evento = new Evento
            {
                NomeEvento = txtNome.Text,

                DataInicio = dtInicio.Date.Value,

                DataFim = dtFim.Date.Value,

                NumeroParticipantes =
                    Convert.ToInt32(txtParticipantes.Text),

                LocalEvento = txtLocal.Text,

                CustoPorParticipante =
                    Convert.ToDouble(txtCusto.Text)
            };

            await Navigation.PushAsync(
                new Views.ResumoEvento()
                {
                    BindingContext = evento
                });
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                ex.Message,
                "OK");
        }
    }
}
