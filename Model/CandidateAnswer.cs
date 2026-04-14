using TestSystem.Model;

public class CandidateAnswer
{
    public int Id { get; set; }
    public int CandidateId { get; set; }
    public Candidate Candidate { get; set; }
    public int TestQuestionsId { get; set; }
    public TestQuestion TestQuestion { get; set; }
    public int SelectedOption { get; set; }
    public int MarksObtained { get; set; }
    public bool IsCorrect { get; set; }
}