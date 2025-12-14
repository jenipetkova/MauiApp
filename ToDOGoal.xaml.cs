using MauiApp1.Helpers;
using MauiApp1.Models;
using MauiApp1.Services;
using System.Collections.ObjectModel;

namespace MauiApp1;

public partial class ToDOGoal : ContentPage
{
    private readonly DataService _dataService;
    public ObservableCollection<Goal> FilteredGoals { get; set; } = new();

    public ToDOGoal(DataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
        LoadGoals();
        BindingContext = this;
    }

    private void LoadGoals()
    {
        var list = _dataService.Goals.Where(g =>
             (!g.Achievements.Any()) ||
             (g.Frequency == GoalFrequency.Daily && !g.Achievements.Any(a => a.Date.Date == DateTime.Today)) ||
             (g.Frequency == GoalFrequency.Weekly && !g.Achievements.Any(a => DateHelper.IsDateInCurrentWeek(a.Date)))
        ).ToList();

        FilteredGoals = new ObservableCollection<Goal>(list);
    }

    private async void OnQuickCompleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Goal goal)
        {
            // Add Achievement
            goal.Achievements.Add(new Achievement { GoalId = goal.Id, Date = DateTime.Now, Points = 10, Goal = goal });

            // Show Penguin
            MainContent.Opacity = 0.1;
            CelebrationOverlay.IsVisible = true;
            await Task.Delay(1500);

            // Hide Penguin and remove item
            CelebrationOverlay.IsVisible = false;
            MainContent.Opacity = 1;
            FilteredGoals.Remove(goal);
        }
    }

    private async void OnHomeClicked(object sender, EventArgs e) => await Navigation.PopToRootAsync();
}