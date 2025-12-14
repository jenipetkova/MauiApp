using MauiApp1.Services;

namespace MauiApp1;

public partial class SelectGoalType : ContentPage
{
    private readonly DataService _dataService;

    public SelectGoalType(DataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
    }

    private async void OnTypeSelected(object sender, TappedEventArgs e)
    {
        // Get the parameter (e.g., "fingoal") from the clicked card
        string selectedType = e.Parameter?.ToString();

        if (!string.IsNullOrEmpty(selectedType))
        {
            // Navigate to the Details page to fill in the rest
            // We pass 'null' for ID because it's a NEW goal
            await Navigation.PushAsync(new GoalDetails(_dataService, null, selectedType));
        }
    }
}