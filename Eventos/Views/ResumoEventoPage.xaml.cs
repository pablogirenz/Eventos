using Eventos.Models;

namespace Eventos.Views;

public partial class ResumoEventoPage : ContentPage
{
    public ResumoEventoPage(Evento evento)
    {
        InitializeComponent();
        BindingContext = evento; // Recebe o objeto enviado pela tela anterior
    }
}