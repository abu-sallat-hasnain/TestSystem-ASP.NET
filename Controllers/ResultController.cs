using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [Route("api/[controller]")]
    public class ResultController : ControllerBase
    {
        private readonly string connectionString;

        public ResultController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM Result", sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            var results = new List<Result>();

            while (reader.Read())
            {
                var result = new Result
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    CandidateId = Convert.ToInt32(reader["CandidateId"]),
                    TotalMarks = Convert.ToInt32(reader["TotalMarks"]),
                    ObtainedMarks = Convert.ToInt32(reader["ObtainedMarks"]),
                    RankOfCandidate = reader["RankOfCandidate"].ToString(),
                    TestId = Convert.ToInt32(reader["TestId"])
                };

                results.Add(result);
            }

            return Ok(results);
        }

        [HttpPost]
        public IActionResult Create(Result result)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "CandidateId, TotalMarks, ObtainedMarks, RankOfCandidate, TestId";
            string vals = "@CandidateId, @TotalMarks, @ObtainedMarks, @RankOfCandidate, @TestId";
            string query = CRUD.Insert("Result", cols, vals);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("CandidateId", result.CandidateId);
            cmd.Parameters.AddWithValue("TotalMarks", result.TotalMarks);
            cmd.Parameters.AddWithValue("ObtainedMarks", result.ObtainedMarks);
            cmd.Parameters.AddWithValue("RankOfCandidate", result.RankOfCandidate);
            cmd.Parameters.AddWithValue("TestId", result.TestId);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Result result)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = @"CandidateId = @CandidateId,
                            TotalMarks = @TotalMarks,
                            ObtainedMarks = @ObtainedMarks,
                            RankOfCandidate = @RankOfCandidate,
                            TestId = @TestId";

            string query = CRUD.Update("Result", cols);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", id);
            cmd.Parameters.AddWithValue("CandidateId", result.CandidateId);
            cmd.Parameters.AddWithValue("TotalMarks", result.TotalMarks);
            cmd.Parameters.AddWithValue("ObtainedMarks", result.ObtainedMarks);
            cmd.Parameters.AddWithValue("RankOfCandidate", result.RankOfCandidate);
            cmd.Parameters.AddWithValue("TestId", result.TestId);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("Result");

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}
