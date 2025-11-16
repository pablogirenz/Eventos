using Eventos.Models;

namespace Eventos.Views;

public partial class CadastroEventoPage : ContentPage
{
    public Evento EventoAtual { get; set; } = new Evento();

    public CadastroEventoPage()
    {
        InitializeComponent();
        BindingContext = EventoAtual;

        dtpck_inicio.MinimumDate = DateTime.Now;
        dtpck_inicio.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dtpck_fim.MinimumDate = dtpck_inicio.Date.AddDays(1);
        dtpck_fim.MaximumDate = dtpck_inicio.Date.AddMonths(6);

    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        // Quando clicar no botão, navega para a página de resumo
        await Navigation.PushAsync(new ResumoEventoPage(EventoAtual));
    }

    private void dtpck_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_inicio = elemento.Date;

        dtpck_fim.MinimumDate = data_selecionada_inicio.AddDays(1);
        dtpck_fim.MaximumDate = data_selecionada_inicio.AddMonths(6);
    }
}