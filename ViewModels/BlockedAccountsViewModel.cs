using CommunityToolkit.Mvvm.Input;
using Dating.Models;
using Dating.Services;
using System.Collections.ObjectModel;

namespace Dating.ViewModels
{
    public partial class BlockedAccountsViewModel : BaseViewModel
    {
        private readonly DatingService _service;
        public ObservableCollection<BlockedAccountResponse> Accounts { get; } = new();
        public BlockedAccountsViewModel(DatingService service) { _service = service; }
        [RelayCommand] public Task RefreshAsync() => RunAsync(async () =>
        {
            Accounts.Clear();
            var all = new List<BlockedAccountResponse>();
            for (int page = 1; ; page++)
            {
                var batch = await _service.GetBlocksAsync(page);
                all.AddRange(batch);
                if (batch.Count < 100) break;
            }
            Accounts.Clear();
            foreach (var account in all.DistinctBy(a => a.AccountId)) Accounts.Add(account);
        });
        [RelayCommand] private Task UnblockAsync(BlockedAccountResponse account) => RunAsync(async () =>
        {
            if (!await Shell.Current.DisplayAlertAsync("Unblock?", "Unblocking will not restore the old match or permission to send messages.", "Unblock", "Cancel")) return;
            await _service.UnblockAsync(account.AccountId);
            Accounts.Remove(account);
        });
    }
}
