using System.ComponentModel;
using System.Runtime.CompilerServices;
using prakt23.Infrastructure;
using prakt23.Models;

namespace prakt23.ViewModels;

[QueryProperty(nameof(TodoItem), "TodoItem")]
public class AddEditViewModel : INotifyPropertyChanged
{
    private TodoItem? todoItem;
    private string title = "";
    private string description = "";
    private DateTime dueDate = DateTime.Today;
    private bool isDone;

    public AddEditViewModel()
    {
        SaveCommand = new Command(async () => await SaveTodo());
    }

    public TodoItem? TodoItem
    {
        get => todoItem;
        set
        {
            todoItem = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PageTitle));

            if (todoItem != null)
                FillForm(todoItem);
        }
    }

    public string PageTitle => TodoItem == null ? "Добавление дела" : "Изменение дела";

    public string Title
    {
        get => title;
        set
        {
            if (title == value)
                return;

            title = value;
            OnPropertyChanged();
        }
    }

    public string Description
    {
        get => description;
        set
        {
            if (description == value)
                return;

            description = value;
            OnPropertyChanged();
        }
    }

    public DateTime DueDate
    {
        get => dueDate;
        set
        {
            if (dueDate == value)
                return;

            dueDate = value;
            OnPropertyChanged();
        }
    }

    public bool IsDone
    {
        get => isDone;
        set
        {
            if (isDone == value)
                return;

            isDone = value;
            OnPropertyChanged();
        }
    }

    public Command SaveCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private async Task SaveTodo()
    {
        if (!IsValid())
        {
            await Shell.Current.DisplayAlert(
                "Ошибка",
                "Заполните все поля и выберите дату не раньше сегодняшней.",
                "ОК");
            return;
        }

        if (TodoItem == null)
        {
            ToDoList.ToDoItems.Add(new TodoItem
            {
                Title = Title.Trim(),
                Description = Description.Trim(),
                DueDate = DueDate,
                IsDone = IsDone
            });
        }
        else
        {
            TodoItem.Title = Title.Trim();
            TodoItem.Description = Description.Trim();
            TodoItem.DueDate = DueDate;
            TodoItem.IsDone = IsDone;
        }

        await Shell.Current.GoToAsync("..");
    }

    private bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Title)
            && !string.IsNullOrWhiteSpace(Description)
            && DueDate.Date >= DateTime.Today;
    }

    private void FillForm(TodoItem item)
    {
        Title = item.Title;
        Description = item.Description;
        DueDate = item.DueDate;
        IsDone = item.IsDone;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
