using System.Collections.ObjectModel;

namespace MauiApp1.Models
{
    public enum GoalType { Finance, Sport, Learning, Personal }
    public enum GoalFrequency { Daily, Weekly, Monthly, None }

    public class Goal
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Matches DataService
        public string Description { get; set; }
        public string Measure { get; set; }
        public int Quantity { get; set; } // Matches DataService (int)
        public GoalType Type { get; set; }
        public GoalFrequency Frequency { get; set; }
        public DateTime DueDate { get; set; } = DateTime.Today;

        public ObservableCollection<Achievement> Achievements { get; set; } = new();

        public string CurrentImage
        {
            get
            {
                return Type switch
                {
                    
                    GoalType.Finance => "fingoal3.png",
                    GoalType.Sport => "healthgoal3.png",
                    GoalType.Learning => "edugoal3.png",
                    GoalType.Personal => "personalgoal3.png"

                };
            }
        }
    }
}