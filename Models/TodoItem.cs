using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace prakt23.Models;

public class TodoItem : INotifyPropertyChanged
{
    private string title = "";
    private string description = "";
    private DateTime dueDate = DateTime.Today;
    private bool isDone;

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

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
