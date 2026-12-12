using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;
namespace Dating.ViewModels
{
    public partial class AdminAuditViewModel : BaseViewModel
    {
        private readonly AdminService _service;
        public ObservableCollection<AdminAuditResponse> Actions { get; } = new();
        public AdminAuditViewModel(AdminService service) { _service = service; }
        [RelayCommand] public Task RefreshAsync() => RunAsync(async () => { Actions.Clear(); foreach (var action in await _service.GetAuditAsync()) Actions.Add(action); });
    }
}
