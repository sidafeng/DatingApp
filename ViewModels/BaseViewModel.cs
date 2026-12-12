using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json;

namespace Dating.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty] private bool isBusy;
        [ObservableProperty] private string errorMessage = string.Empty;
        [ObservableProperty] private string statusMessage = string.Empty;

        protected async Task RunAsync(Func<Task> action)
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = string.Empty;
            StatusMessage = string.Empty;
            try { await action(); }
            catch (UnauthorizedAccessException exception)
            {
                ErrorMessage = exception.Message;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (HttpRequestException exception)
            {
                ErrorMessage = exception.StatusCode.HasValue ? exception.Message
                    : "Cannot reach the API. Make sure the local API is running and try again.";
            }
            catch (TaskCanceledException) { ErrorMessage = "The request timed out. Please try again."; }
            catch (JsonException) { ErrorMessage = "The server returned an unreadable response. Please try again."; }
            catch (Exception) { ErrorMessage = "The operation could not be completed. Please try again."; }
            finally { IsBusy = false; }
        }
    }
}
