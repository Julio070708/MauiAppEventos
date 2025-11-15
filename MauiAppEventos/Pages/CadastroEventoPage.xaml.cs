using MauiAppEventos.Models;
using System.Windows.Input;

namespace MauiAppEventos.Pages;

public partial class CadastroEventoPage : ContentPage
{
    public Evento Evento { get; set; }           // ✅ public
    public ICommand SalvarEventoCommand { get; set; }

    public CadastroEventoPage()
    {
        InitializeComponent();

        // Criar o objeto Evento
        Evento = new Evento();

        // Criar o comando do botão
        SalvarEventoCommand = new Command(SalvarEvento);

        // Definir BindingContext
        BindingContext = this;
    }

    private async void SalvarEvento()
    {
        // Validação básica
        if (string.IsNullOrEmpty(Evento.Nome) || Evento.DataFim < Evento.DataInicio)
        {
            await DisplayAlert("Erro", "Preencha os dados corretamente!", "OK");
            return;
        }

        // Navega para a página de Resumo, passando o evento
        await Navigation.PushAsync(new ResumoEventoPage(Evento));
    }
}
