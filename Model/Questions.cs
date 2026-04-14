namespace TestSystem.Model
{
    public class Questions
    {
        public int Id { get; set; }
        public string Statement { get; set; }
        public int TestSubjectID { get; set; }
        public TestSubject TestSubject { get; set; }
        public int QuestionTypeId { get; set; }
        public QuestionType QuestionType { get; set; }
    }
}
