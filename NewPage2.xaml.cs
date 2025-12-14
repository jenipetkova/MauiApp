using MauiApp1.Models;
using MauiApp1.Services;
using System.Collections.ObjectModel;

namespace MauiApp1;

public partial class NewPage2 : ContentPage
{
    private readonly DataService _dataService;

    // Properties for the UI
    public ObservableCollection<Goal> FilteredGoals { get; set; } = new();
    public string PageTitle { get; set; }

    public NewPage2(DataService dataService, string categoryType)
    {
        InitializeComponent();
        _dataService = dataService;

        // Set the title
        PageTitle = $"{categoryType} Details";

        // Filter the list based on what was clicked
        LoadFilteredGoals(categoryType);

        // Bind the UI to this code
        BindingContext = this;
    }

    private void LoadFilteredGoals(string categoryType)
    {
        // Convert the string (e.g., "Finance") to the Enum
        if (Enum.TryParse<GoalType>(categoryType, true, out var typeEnum))
        {
            var goals = _dataService.Goals.Where(g => g.Type == typeEnum).ToList();
            FilteredGoals = new ObservableCollection<Goal>(goals);
        }
    }

    // --- HOME BUTTON LOGIC ---
    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}