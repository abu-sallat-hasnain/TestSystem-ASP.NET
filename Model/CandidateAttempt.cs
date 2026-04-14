using TestSystem.Model;

namespace TestSystem.Models
{
    public class CandidateAttempt
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public Candidate Candidate { get; set; }
        public int TestId { get; set; }
        public Test Test { get; set; }
        public int FinalPaperId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
    }
}
