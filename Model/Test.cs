using System.ComponentModel.DataAnnotations;

namespace TestSystem.Model
{
    public class Test
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Venue { get; set; }
        public DateTime TestDate { get; set; }
        public int QuestionMarks { get; set; }
        public bool IsNegativeMarking { get; set; }
        public int TotalMarks { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public string TotalMark { get; set; }
    }
}
