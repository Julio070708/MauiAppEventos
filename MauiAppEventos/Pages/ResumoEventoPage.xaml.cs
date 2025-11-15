using MauiAppEventos.Models;

namespace MauiAppEventos.Pages;

public partial class ResumoEventoPage : ContentPage
{
    public Evento Evento { get; set; }   // ✅ public

    public ResumoEventoPage(Evento evento)   // ✅ parâmetro público
    {
        InitializeComponent();
        Evento = evento;

        // Define o BindingContext como o evento passado
        BindingContext = Evento;
    }
}
