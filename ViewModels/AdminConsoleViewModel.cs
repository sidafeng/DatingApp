using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;
namespace Dating.ViewModels
{
    public partial class AdminConsoleViewModel : BaseViewModel
    {
        private readonly AdminService _admin;
        private readonly SessionService _sessions;
        private string _loadedSearch = string.Empty;
        [ObservableProperty] private string searchText = string.Empty;
        [ObservableProperty] [NotifyPropertyChangedFor(nameof(ResultsSummary))] private int totalCount;
        [ObservableProperty] private int selectedPageSize = 10;
        [ObservableProperty] private int currentPage = 1;
        [ObservableProperty] private int totalPages = 1;
        [ObservableProperty] private bool hasPrevious;
        [ObservableProperty] private bool hasNext;
        public int[] PageSizes { get; } = { 10, 50, 100 };
        public string ResultsSummary => TotalCount == 1 ? "1 account found" : $"{TotalCount} accounts found";
        public ObservableCollection<AdminAccountResponse> Accounts { get; } = new();
        public AdminConsoleViewModel(AdminService admin, SessionService sessions) { _admin = admin; _sessions = sessions; }
        partial void OnSelectedPageSizeChanged(int value) => SearchCommand.Execute(null);
        [RelayCommand] public Task SearchAsync() => RunAsync(async () =>
        {
            if ((await _sessions.GetAsync())?.IsAdmin != true) { await Shell.Current.GoToAsync("//AccountRoot"); return; }
            await LoadPageAsync(1, SearchText.Trim());
        });
        private async Task LoadPageAsync(int page, string search)
        {
            int pageSize = SelectedPageSize;
            var result = await _admin.GetAccountsAsync(search, page, pageSize);
            int pages = Math.Max(1, (int)Math.Ceiling((double)result.TotalCount / pageSize));
            if (page > pages) result = await _admin.GetAccountsAsync(search, pages, pageSize);
            Accounts.Clear();
            foreach (var account in result.Items) Accounts.Add(account);
            _loadedSearch = search;
            CurrentPage = result.Page; TotalCount = result.TotalCount; TotalPages = pages;
            HasPrevious = CurrentPage > 1; HasNext = CurrentPage < TotalPages;
        }
        [RelayCommand] private Task PreviousPageAsync() => RunAsync(async () => { if (HasPrevious) await LoadPageAsync(CurrentPage - 1, _loadedSearch); });
        [RelayCommand] private Task NextPageAsync() => RunAsync(async () => { if (HasNext) await LoadPageAsync(CurrentPage + 1, _loadedSearch); });
        [RelayCommand] private Task EditAsync(AdminAccountResponse account) => Shell.Current.GoToAsync(nameof(AdminAccountPage), new Dictionary<string, object> { ["AccountId"] = account.AccountId });
        [RelayCommand] private Task AuditAsync() => Shell.Current.GoToAsync(nameof(AdminAuditPage));
        [RelayCommand] private Task LogoutAsync() => RunAsync(async () => { _sessions.Clear(); await Shell.Current.GoToAsync("//LoginPage"); });
    }
}
