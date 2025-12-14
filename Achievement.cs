namespace MauiApp1.Models
{
    public class Achievement
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid GoalId { get; set; }

        public DateTime Date { get; set; }
        public int Points { get; set; }
        public Goal Goal { get; set; }
    }
}