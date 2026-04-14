using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CandidateAnswerController : ControllerBase
    {
        private readonly string connectionString;

        public CandidateAnswerController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: /CandidateAnswer
        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = "SELECT * FROM CandidateAnswer";
            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            var answers = new List<CandidateAnswer>();

            while (reader.Read())
            {
                var answer = new CandidateAnswer
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    CandidateId = Convert.ToInt32(reader["CandidateId"]),
                    TestQuestionsId = Convert.ToInt32(reader["TestQuestionId"]),
                    MarksObtained = Convert.ToInt32(reader["MarksObtained"]),
                    IsCorrect = Convert.ToBoolean(reader["IsCorrect"])
                };

                answers.Add(answer);
            }

            return Ok(answers);
        }

        // POST: /CandidateAnswer
        [HttpPost]
        public IActionResult CreateAnswer(CandidateAnswer answer)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "CandidateId, TestQuestionId, SelectedOptionId, MarksObtained, IsCorrect";
            string vals = "@CandidateId, @TestQuestionId, @SelectedOptionId, @MarksObtained, @IsCorrect";
            string query = $"INSERT INTO CandidateAnswer ({cols}) VALUES ({vals})";

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("@TestQuestionId", answer.TestQuestionsId);
            cmd.Parameters.AddWithValue("@SelectedOption", answer.SelectedOption);
            cmd.Parameters.AddWithValue("@MarksObtained", answer.MarksObtained);
            cmd.Parameters.AddWithValue("@IsCorrect", answer.IsCorrect);
            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        // PUT: /CandidateAnswer/{id}
        [HttpPut("{id:int}")]
        public IActionResult UpdateAnswer(int id, CandidateAnswer answer)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "CandidateId=@CandidateId, TestQuestionId=@TestQuestionId, SelectedOptionId=@SelectedOptionId, MarksObtained=@MarksObtained, IsCorrect=@IsCorrect";
            string query = $"UPDATE CandidateAnswer SET {cols} WHERE Id=@Id";

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("@TestQuestionId", answer.TestQuestionsId);
            cmd.Parameters.AddWithValue("@SelectedOption", answer.SelectedOption);
            cmd.Parameters.AddWithValue("@MarksObtained", answer.MarksObtained);
            cmd.Parameters.AddWithValue("@IsCorrect", answer.IsCorrect);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        // DELETE: /CandidateAnswer/{id}
        [HttpDelete("{id:int}")]
        public IActionResult DeleteAnswer(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = "DELETE FROM CandidateAnswer WHERE Id=@Id";
            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("@Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}