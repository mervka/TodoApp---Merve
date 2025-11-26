using System.Linq;
using CetTodoApp.Data;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();

        FakeDb.AddToDo("Test1", DateTime.Now.AddDays(-1));
        FakeDb.AddToDo("Test2", DateTime.Now.AddDays(1));
        FakeDb.AddToDo("Test3", DateTime.Now);

        RefreshListView();
    }

    private async void AddButton_OnClicked(object? sender, EventArgs e)
    {
        var titleText = Title.Text?.Trim();
        var dueDate   = DueDate.Date;
        
        if (string.IsNullOrWhiteSpace(titleText))
        {
            await DisplayAlert("Validation", "PLEASE ENTER A TITLE.", "OK");
            return;
        }

        if (dueDate < DateTime.Today)
        {
            await DisplayAlert("Validation", "DUE DATE CANNOT BE IN THE PAST!", "OK");
            return;
        }

        FakeDb.AddToDo(titleText.Trim(), DueDate.Date);
        Title.Text   = string.Empty;
        DueDate.Date = DateTime.Today;
        RefreshListView();
    }

    private void RefreshListView()
    {
        TasksListView.ItemsSource = null;
        TasksListView.ItemsSource = FakeDb.Data
            .Where(x => !x.IsComplete ||
                        (x.IsComplete && x.DueDate > DateTime.Now.AddDays(-1)))
            .ToList();
    }
    
    private void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is TodoItem item)
        {
            FakeDb.ChageCompletionStatus(item);

            RefreshListView();
        }
        if (sender is ListView listView)
            listView.SelectedItem = null;
    }

    private void OnItemCheckChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is TodoItem item)
        {
            bool wasOverdueAndIncomplete = item.IsOverdue;
            item.IsComplete = e.Value;
            if (wasOverdueAndIncomplete && e.Value)
            {
                RefreshListView();
            }
        }
    }
}

