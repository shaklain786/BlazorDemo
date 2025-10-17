using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.VisualStudio.PlatformUI;
using System.Threading.Tasks;

namespace BlazorDemo.Shared.ViewModels
{
    public abstract partial class ViewModelBase : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
    {
        // Optional: UI state properties can go here (loading, error message, etc.)

        [RelayCommand]
        public virtual async Task LoadAsync()
        {
            await Task.CompletedTask.ConfigureAwait(false);
        }

        public virtual async Task OnInitializedAsync()
        {
            await LoadAsync().ConfigureAwait(true);
        }

        // Trigger property change notifications
        protected virtual void NotifyStateChanged() =>
            OnPropertyChanged(string.Empty);
    }
}
