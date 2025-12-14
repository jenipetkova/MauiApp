using MauiApp1.Models;
using System.Collections.ObjectModel;

namespace MauiApp1.Services
{
    public class DataService
    {
        public ObservableCollection<Goal> Goals { get; set; } = new();

        public DataService()
        {
            // Sample Data - Notice Quantity is a number (5), not text ("5")
            Goals.Add(new Goal
            {
                Id = Guid.NewGuid(),
                Description = "Run 5km",
                Measure = "km",
                Quantity = 5,   // FIXED: This is now an int
                Type = GoalType.Sport,
                Frequency = GoalFrequency.Daily,
                DueDate = DateTime.Now.AddDays(30)
            });

            Goals.Add(new Goal
            {
                Id = Guid.NewGuid(),
                Description = "Save Money",
                Measure = "BGN",
                Quantity = 100, // FIXED: This is now an int
                Type = GoalType.Finance,
                Frequency = GoalFrequency.Monthly,
                DueDate = DateTime.Now.AddMonths(1)
            });
        }

        public void AddGoal(Goal goal)
        {
            Goals.Add(goal);
        }

        public void RemoveGoal(Goal goal)
        {
            Goals.Remove(goal);
        }

        // FIXED: Now accepts Guid to match your Model
        public Goal? GetGoalById(Guid id)
        {
            return Goals.FirstOrDefault(g => g.Id == id);
        }
    }
}