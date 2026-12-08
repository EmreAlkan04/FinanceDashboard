namespace FinanceDashboard.Client.Model
{
    public class FortuneModel
    {
        public FortuneModel(double worth, DateTime timestamp)
        {
            Worth = worth;
            Timestamp = timestamp;
        }

        public FortuneModel() { }

        public Guid Guid { get; set; }
        public double Worth { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
