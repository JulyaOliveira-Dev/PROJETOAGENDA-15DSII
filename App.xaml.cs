namespace Mauiagenda15DSII;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(
            new MainPage());
    }
}