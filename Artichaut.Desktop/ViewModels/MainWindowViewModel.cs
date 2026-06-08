using System;
using System.Net.Http;
using System.Threading.Tasks;
using Artichaut.ApiClient;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Artichaut.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IAuthClient _auth;
    
    public MainWindowViewModel(IAuthClient auth) => _auth = auth;
    
    [ObservableProperty] private string _username = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string? _statusMessage;
    [ObservableProperty] private bool _isBusy;

    [RelayCommand]
    private async Task LoginAsync()
    {
        StatusMessage = null;
        IsBusy = true;
        try
        {
            bool ok = await _auth.LoginAsync(Username, Password);
            StatusMessage = ok
                ? $"Connecté en tant que {Username}"
                : "Identifiants incorrects.";
        }
        catch (HttpRequestException)
        {
            StatusMessage = "Impossible de joindre le serveur. Vérifie que l'Api est lancée.";
        }
        catch (ArgumentException)
        {
            StatusMessage = "Renseignez votre identifiant et votre mot de passe.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
