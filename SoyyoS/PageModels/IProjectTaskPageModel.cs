using CommunityToolkit.Mvvm.Input;
using SoyyoS.Models;

namespace SoyyoS.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}