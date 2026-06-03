using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using prakt23.Infrastructure;
using prakt23.Models;
using prakt23.Views;

namespace prakt23.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    public MainViewModel()
    {
        AddCommand = new Command(async () => await AddTodo());
        UpdateCommand = new Command<TodoItem>(async todo => await UpdateTodo(todo));
        DeleteCommand = new Command<TodoItem>(async todo => await DeleteTodo(todo));
    }

    public ObservableCollection<TodoItem> Todos
    {
        get => ToDoList.ToDoItems;
        set
        {
            ToDoList.ToDoItems = value;
            OnPropertyChanged();
        }
    }

    public Command AddCommand { get; }
    public Command<TodoItem> UpdateCommand { get; }
    public Command<TodoItem> DeleteCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private async Task AddTodo()
    {
        await Shell.Current.GoToAsync(nameof(AddPage));
    }

    private async Task UpdateTodo(TodoItem todo)
    {
        if (todo == null)
            return;

        var parameters = new Dictionary<string, object>
        {
            { "TodoItem", todo }
        };

        await Shell.Current.GoToAsync(nameof(AddPage), parameters);
    }

    private async Task DeleteTodo(TodoItem todo)
    {
        if (todo == null)
            return;

        bool result = await Shell.Current.DisplayAlert(
            "Удаление",
            "Вы уверены, что хотите удалить дело?",
            "Да",
            "Нет");

        if (result)
            ToDoList.ToDoItems.Remove(todo);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
