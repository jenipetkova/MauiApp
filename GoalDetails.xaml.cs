using MauiApp1.Models;
using MauiApp1.Services;
using System.Net.Http.Json;

namespace MauiApp1;

public partial class GoalDetails : ContentPage
{
    private readonly DataService _dataService;
    private Goal _goal;
    private readonly HttpClient _httpClient = new HttpClient();

    // API Helper Classes
    public class WeatherResponse { public CurrentWeather current_weather { get; set; } }
    public class CurrentWeather { public double temperature { get; set; } }
    public class ExchangeRateResponse { public Dictionary<string, double> rates { get; set; } }
    public class ZenQuote { public string q { get; set; } public string a { get; set; } }

    public GoalDetails(DataService dataService, Guid? GoalId, string? gType)
    {
        InitializeComponent();
        _dataService = dataService;

        if (GoalId != null)
        {
            _goal = _dataService.GetGoalById(GoalId.Value)!;
            checkButton.IsVisible = true;
        }
        else
        {
            GoalType _goalType = GoalType.Finance;
            if (gType != null)
            {
                switch (gType)
                {
                    case "fingoal": _goalType = GoalType.Finance; break;
                    case "edugoal": _goalType = GoalType.Learning; break;
                    case "personalgoal": _goalType = GoalType.Personal; break;
                    case "healthgoal": _goalType = GoalType.Sport; break;
                    default: Enum.TryParse(gType, out _goalType); break;
                }
            }
            _goal = new Goal { Type = _goalType };
            checkButton.IsVisible = false;
        }

        BindingContext = _goal;
        InitializePicker();
        LoadAPI();
    }

    private void InitializePicker()
    {
        TypePicker.SelectedItem = _goal.Frequency switch
        {
            GoalFrequency.Daily => "Ежедневно",
            GoalFrequency.Weekly => "Седмично",
            GoalFrequency.Monthly => "Месечно",
            _ => "Дата"
        };
        bool isDate = _goal.Frequency == GoalFrequency.None;
        if (DateSection != null) DateSection.IsVisible = isDate;
    }

    public void OnPickerSelectedIndexChanged(object sender, EventArgs e)
    {
        if (TypePicker.SelectedItem == null) return;
        string selected = TypePicker.SelectedItem.ToString();
        bool isDate = selected == "Дата";
        if (DateSection != null) DateSection.IsVisible = isDate;
        _goal.Frequency = selected switch
        {
            "Ежедневно" => GoalFrequency.Daily,
            "Седмично" => GoalFrequency.Weekly,
            "Месечно" => GoalFrequency.Monthly,
            _ => GoalFrequency.None
        };
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    public async void OnSaveClicked(object sender, EventArgs e)
    {
        if (!_dataService.Goals.Any(g => g.Id == _goal.Id))
        {
            _dataService.Goals.Add(_goal);
        }
        await Navigation.PushAsync(new MyGoals(_dataService));
    }

    public async void OnCheckClicked(object sender, EventArgs e)
    {
        var achievement = new Achievement
        {
            GoalId = _goal.Id,
            Date = DateTime.Now,
            Points = 10,
            Goal = _goal
        };
        _goal.Achievements.Add(achievement);

        // Animation
        MainContent.Opacity = 0.1;
        CelebrationOverlay.IsVisible = true;
        await Task.Delay(2500);

        // Navigation
        await Navigation.PushAsync(new MyGoals(_dataService));
    }

    private async void LoadAPI()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet) { APIResult.Text = "No Internet"; return; }
        try
        {
            APIResult.Text = "Loading...";
            switch (_goal.Type)
            {
                case GoalType.Finance:
                    var rateData = await _httpClient.GetFromJsonAsync<ExchangeRateResponse>("https://api.exchangerate-api.com/v4/latest/USD");
                    if (rateData != null && rateData.rates.ContainsKey("EUR")) APIResult.Text = $"USD to EUR: {rateData.rates["EUR"]}";
                    break;
                case GoalType.Sport:
                    var weatherData = await _httpClient.GetFromJsonAsync<WeatherResponse>("https://api.open-meteo.com/v1/forecast?latitude=42.6977&longitude=23.3219&current_weather=true");
                    if (weatherData != null) APIResult.Text = $"Sofia Temp: {weatherData.current_weather.temperature}°C";
                    break;
                default:
                    var quoteData = await _httpClient.GetFromJsonAsync<List<ZenQuote>>("https://zenquotes.io/api/random/");
                    if (quoteData != null && quoteData.Any()) APIResult.Text = $"\"{quoteData[0].q}\"";
                    break;
            }
        }
        catch { APIResult.Text = "API Unavailable"; }
    }
}