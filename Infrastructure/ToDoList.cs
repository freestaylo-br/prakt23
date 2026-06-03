using System.Collections.ObjectModel;
using System.Text.Json;
using prakt23.Models;

namespace prakt23.Infrastructure;

public static class ToDoList
{
    private static readonly string FilePath = Path.Combine(FileSystem.AppDataDirectory, "todos.json");

    static ToDoList()
    {
        if (!File.Exists(FilePath))
        {
            ToDoItems = new ObservableCollection<TodoItem>();
            return;
        }

        try
        {
            using StreamReader reader = new(FilePath);
            string json = reader.ReadToEndAsync().Result;
            ToDoItems = JsonSerializer.Deserialize<ObservableCollection<TodoItem>>(json) ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            ToDoItems = new ObservableCollection<TodoItem>();
        }
    }

    public static ObservableCollection<TodoItem> ToDoItems { get; set; }

    public static async void SaveData(object? sender = null, EventArgs? e = null)
    {
        try
        {
            string json = JsonSerializer.Serialize(ToDoItems);

            using StreamWriter writer = new(FilePath);
            await writer.WriteLineAsync(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
