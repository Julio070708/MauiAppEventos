using MauiAppEventos.Pages;

namespace MauiAppEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Abre a página de cadastro dentro de um NavigationPage
        MainPage = new NavigationPage(new CadastroEventoPage());
    }
}
