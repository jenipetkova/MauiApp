using MauiApp1.Services;
using MauiApp1.Models;
using System.Linq; // Required for .Sum()

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly DataService _dataService;

        public MainPage()
        {
            InitializeComponent();
            _dataService = new DataService();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // FIXED: Uses Sum() correctly on Achievements
            int totalPoints = _dataService.Goals.Sum(g => g.Achievements.Sum(a => a.Points));

            if (AchievedPointsLabel != null)
                AchievedPointsLabel.Text = $"{totalPoints} Точки";

            int completedGoalsCount = _dataService.Goals.Count(g => g.Achievements.Any());
            int totalGoalsCount = _dataService.Goals.Count;

            if (TotalGoalsLabel != null)
                TotalGoalsLabel.Text = $"{completedGoalsCount} / {totalGoalsCount} Изпълнени";
        }

        public async void OnClickAchivements(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NewPage1(_dataService));
        }

        public async void OnClickMyGoals(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyGoals(_dataService));
        }

        public async void OnClickTodo(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ToDOGoal(_dataService));
        }
    }
}