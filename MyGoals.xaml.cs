using MauiApp1.Models;
using MauiApp1.Services;
using System.Collections.ObjectModel;

namespace MauiApp1;

public partial class MyGoals : ContentPage
{
    private readonly DataService _dataService;
    public ObservableCollection<Goal> FilteredGoals { get; set; } = new();

    public MyGoals(DataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyFilter("All");
    }

    private void OnFilterClicked(object sender, EventArgs e)
    {
        string filterType;
        if (sender is ImageButton btn) filterType = btn.CommandParameter.ToString();
        else if (sender is View view && view.GestureRecognizers.Count > 0)
        {
            var tap = (TapGestureRecognizer)view.GestureRecognizers[0];
            filterType = tap.CommandParameter.ToString();
        }
        else return;

        ApplyFilter(filterType);
    }

    private void ApplyFilter(string filterType)
    {
        FilteredGoals.Clear();
        if (filterType == "All")
        {
            foreach (var goal in _dataService.Goals) FilteredGoals.Add(goal);
        }
        else
        {
            if (Enum.TryParse<GoalType>(filterType, out var typeEnum))
            {
                var matchingGoals = _dataService.Goals.Where(g => g.Type == typeEnum);
                foreach (var goal in matchingGoals) FilteredGoals.Add(goal);
            }
        }
    }

    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Goal selected)
        {
            await Navigation.PushAsync(new GoalDetails(_dataService, selected.Id, null));
        }
        ((CollectionView)sender).SelectedItem = null;
    }

    private async void OnAddButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SelectGoalType(_dataService));
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        // This handles both ImageButton and Button
        if (sender is Button btn && btn.CommandParameter is Goal goal)
        {
            bool answer = await DisplayAlert("Delete?", $"Are you sure you want to delete '{goal.Description}'?", "Yes", "No");
            if (answer)
            {
                _dataService.Goals.Remove(goal);
                FilteredGoals.Remove(goal);
            }
        }
    }
}