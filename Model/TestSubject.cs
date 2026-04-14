namespace TestSystem.Model
{
    public class TestSubject
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public Test Test { get; set; }
        public int SubjectId { get; set; }
        public Subjects Subjects { get; set; }
    }
}
