using System.Windows.Input;
using TaskManagerApp.Data;
using TaskManagerApp.Models;

namespace TaskManagerApp.ViewModels;

[QueryProperty(nameof(TaskItem), "TaskItem")]
[QueryProperty(nameof(IsNew), "IsNew")]
public class TaskDetailViewModel : BaseViewModel
{
    private readonly SyncTaskRepository _repository;

    private TaskItem _taskItem = new();
    private bool _isNew;
    private bool _isEditing;

    private string _editTitle = string.Empty;
    private string _editDescription = string.Empty;
    private string _editPriority = string.Empty;
    private DateTime _editDueDate;

    public TaskItem TaskItem
    {
        get => _taskItem;
        set
        {
            SetProperty(ref _taskItem, value);
            EditTitle = value.Title;
            EditDescription = value.Description;
            EditPriority = value.Priority;
            EditDueDate = value.DueDate;
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(PriorityColor));
        }
    }

    public bool IsNew
    {
        get => _isNew;
        set
        {
            SetProperty(ref _isNew, value);
            if (value) IsEditing = true;
        }
    }

    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    public string EditTitle
    {
        get => _editTitle;
        set => SetProperty(ref _editTitle, value);
    }

    public string EditDescription
    {
        get => _editDescription;
        set => SetProperty(ref _editDescription, value);
    }

    public string EditPriority
    {
        get => _editPriority;
        set => SetProperty(ref _editPriority, value);
    }

    public DateTime EditDueDate
    {
        get => _editDueDate;
        set => SetProperty(ref _editDueDate, value);
    }

    public string StatusText => TaskItem.IsCompleted ? "Завершена" : "В работе";
    public Color StatusColor => TaskItem.IsCompleted
        ? Color.FromArgb("#4CAF50")
        : Color.FromArgb("#FF9800");

    public Color PriorityColor => TaskItem.Priority switch
    {
        "Высокий" => Color.FromArgb("#F44336"),
        "Средний" => Color.FromArgb("#FF9800"),
        "Низкий" => Color.FromArgb("#4CAF50"),
        _ => Color.FromArgb("#9E9E9E")
    };

    public ICommand ToggleStatusCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand GoBackCommand { get; }
    public ICommand SetHighPriorityCommand { get; }
    public ICommand SetMediumPriorityCommand { get; }
    public ICommand SetLowPriorityCommand { get; }

    public TaskDetailViewModel(SyncTaskRepository repository)
    {
        _repository = repository;

        ToggleStatusCommand = new Command(async () => await OnToggleStatus());
        EditCommand = new Command(() => IsEditing = true);
        SaveCommand = new Command(async () => await OnSave());
        CancelEditCommand = new Command(OnCancelEdit);
        DeleteCommand = new Command(async () => await OnDelete());
        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        SetHighPriorityCommand = new Command(() => EditPriority = "Высокий");
        SetMediumPriorityCommand = new Command(() => EditPriority = "Средний");
        SetLowPriorityCommand = new Command(() => EditPriority = "Низкий");
    }

    private async Task OnToggleStatus()
    {
        TaskItem.IsCompleted = !TaskItem.IsCompleted;
        await _repository.SaveTaskAsync(TaskItem);
        OnPropertyChanged(nameof(TaskItem));
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(StatusColor));
    }

    private async Task OnSave()
    {
        TaskItem.Title = EditTitle;
        TaskItem.Description = EditDescription;
        TaskItem.Priority = EditPriority;
        TaskItem.DueDate = EditDueDate;

        try
        {
            await _repository.SaveTaskAsync(TaskItem);
            OnPropertyChanged(nameof(TaskItem));
            OnPropertyChanged(nameof(PriorityColor));
            IsEditing = false;

            if (IsNew)
            {
                IsNew = false;
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Ошибка", $"Не удалось сохранить: {ex.Message}", "OK");
        }
    }

    private void OnCancelEdit()
    {
        EditTitle = TaskItem.Title;
        EditDescription = TaskItem.Description;
        EditPriority = TaskItem.Priority;
        EditDueDate = TaskItem.DueDate;
        IsEditing = false;
    }

    private async Task OnDelete()
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Удаление", "Удалить эту задачу?", "Да", "Отмена");
        if (confirm)
        {
            try
            {
                await _repository.DeleteTaskAsync(TaskItem);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Ошибка", $"Не удалось удалить: {ex.Message}", "OK");
            }
            await Shell.Current.GoToAsync("..");
        }
    }
}
