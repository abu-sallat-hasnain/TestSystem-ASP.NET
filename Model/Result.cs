namespace TestSystem.Model
{
    public class Result
     {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public int TotalMarks { get; set; }
        public int ObtainedMarks { get; set; }
        public string RankOfCandidate { get; set; }
        public Candidate Candidate { get; set; }
        public int TestId { get; set; }
        public Test Test { get; set; }
    }
}

