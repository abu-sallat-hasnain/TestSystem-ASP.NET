namespace TestSystem.Model
{
    public class Options
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public Questions Questions { get; set; }
        public string OptionText { get; set; }
        public bool IsCorrect { get; set; }
    }
}
