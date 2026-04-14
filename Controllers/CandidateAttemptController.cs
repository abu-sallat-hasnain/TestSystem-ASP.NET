using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Models;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CandidateAttemptController : ControllerBase
    {
        private readonly string connectionString;

        public CandidateAttemptController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM CandidateAttempt", sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();
            var attempts = new List<CandidateAttempt>();

            while (reader.Read())
            {
                var attempt = new CandidateAttempt
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    CandidateId = Convert.ToInt32(reader["CandidateId"]),
                    TestId = Convert.ToInt32(reader["TestId"]),
                    StartTime = Convert.ToDateTime(reader["StartTime"]),
                    EndTime = Convert.ToDateTime(reader["EndTime"]),
                    Status = reader["Status"].ToString()
                };
                attempts.Add(attempt);
            }

            return Ok(attempts);
        }

        [HttpPost]
        public IActionResult CreateAttempt(CandidateAttempt attempt)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Id, CandidateId, TestId, FinalPaperId, StartTime, EndTime, Status";
            string vals = "@Id, @CandidateId, @TestId, @FinalPaperId, @StartTime, @EndTime, @Status";
            string query = CRUD.Insert("CandidateAttempt", cols, vals);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", attempt.Id);
            cmd.Parameters.AddWithValue("CandidateId", attempt.CandidateId);
            cmd.Parameters.AddWithValue("TestId", attempt.TestId);
            cmd.Parameters.AddWithValue("FinalPaperId", attempt.FinalPaperId);
            cmd.Parameters.AddWithValue("StartTime", attempt.StartTime);
            cmd.Parameters.AddWithValue("EndTime", attempt.EndTime);
            cmd.Parameters.AddWithValue("Status", attempt.Status);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateAttempt(int id, CandidateAttempt attempt)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "CandidateId = @CandidateId, TestId = @TestId, FinalPaperId = @FinalPaperId, StartTime = @StartTime, EndTime = @EndTime, Status = @Status";
            string query = CRUD.Update("CandidateAttempt", cols);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", id);
            cmd.Parameters.AddWithValue("CandidateId", attempt.CandidateId);
            cmd.Parameters.AddWithValue("TestId", attempt.TestId);
            cmd.Parameters.AddWithValue("FinalPaperId", attempt.FinalPaperId);
            cmd.Parameters.AddWithValue("StartTime", attempt.StartTime);
            cmd.Parameters.AddWithValue("EndTime", attempt.EndTime);
            cmd.Parameters.AddWithValue("Status", attempt.Status);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteAttempt(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("CandidateAttempt");

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}
