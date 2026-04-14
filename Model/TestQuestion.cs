namespace TestSystem.Model
{
    public class TestQuestion
    {
            public int Id { get; set; }
            public int TestId { get; set; }
            public int QuestionId { get; set; }

            public int QuestionMarks { get; set; }
            public bool IsNegativeMarking { get; set; }
        }
    }

