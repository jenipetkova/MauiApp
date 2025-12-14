using MauiApp1.Models;
using MauiApp1.Services;
using System.Linq;

namespace MauiApp1
{
    // Ensure this class name matches the x:Class in your XAML
    public partial class NewPage1 : ContentPage
    {
        private readonly DataService _dataService;

        // UI Properties
        public string FinanceStats { get; set; }
        public string LearningStats { get; set; }
        public string HealthStats { get; set; }
        public string PersonalStats { get; set; }

        public NewPage1(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CalculateStats();

            // Refresh the UI bindings
            BindingContext = null;
            BindingContext = this;
        }

        private void CalculateStats()
        {
            FinanceStats = GetStatsString(GoalType.Finance);
            LearningStats = GetStatsString(GoalType.Learning);
            HealthStats = GetStatsString(GoalType.Sport);
            PersonalStats = GetStatsString(GoalType.Personal);
        }

        private string GetStatsString(GoalType type)
        {
            // Logic: Filter goals by type
            var goals = _dataService.Goals.Where(g => g.Type == type).ToList();

            if (!goals.Any())
                return "Няма активни цели";

            // Calculate numbers
            int totalPoints = goals.Sum(g => g.Achievements.Sum(a => a.Points));
            int executions = goals.Sum(g => g.Achievements.Count);
            int totalGoals = goals.Count;

            // Format: "150 pts \n 5 Done / 3 Goals"
            return $"{totalPoints} Точки\n{executions} Изп. / {totalGoals} Цели";
        }

        // New method to handle the Card Tap
        private async void OnCardTapped(object sender, TappedEventArgs e)
        {
            var category = e.Parameter?.ToString();
            if (!string.IsNullOrEmpty(category))
            {
                // Navigate to details
                await Navigation.PushAsync(new NewPage2(_dataService, category));
            }
        }

        // Keep this for backward compatibility if needed
        private async void OnSelectGoalTypeCliked(object sender, EventArgs e)
        {
            var button = sender as ImageButton;
            var goalType = button?.CommandParameter?.ToString();
            await Navigation.PushAsync(new NewPage2(_dataService, goalType));
        }
    }
}