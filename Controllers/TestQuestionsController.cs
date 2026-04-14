using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestQuestionsController : ControllerBase
    {
        private readonly string connectionString;

        public TestQuestionsController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TestQuestions", sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            var list = new List<TestQuestion>();

            while (reader.Read())
            {
                var item = new TestQuestion
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    TestId = Convert.ToInt32(reader["TestId"]),
                    QuestionId = Convert.ToInt32(reader["QuestionId"]),
                    QuestionMarks = Convert.ToInt32(reader["QuestionMarks"]),
                    IsNegativeMarking = Convert.ToBoolean(reader["IsNegativeMarking"])
                };

                list.Add(item);
            }

            return Ok(list);
        }

        [HttpPost]
        public IActionResult Create(TestQuestion testQuestion)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "TestId, QuestionId, QuestionMarks, IsNegativeMarking";
            string vals = "@TestId, @QuestionId, @QuestionMarks, @IsNegativeMarking";
            string query = CRUD.Insert("TestQuestions", cols, vals);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("TestId", testQuestion.TestId);
            cmd.Parameters.AddWithValue("QuestionId", testQuestion.QuestionId);
            cmd.Parameters.AddWithValue("QuestionMarks", testQuestion.QuestionMarks);
            cmd.Parameters.AddWithValue("IsNegativeMarking", testQuestion.IsNegativeMarking);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, TestQuestion testQuestion)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = @"TestId = @TestId,
                QuestionId = @QuestionId,
                QuestionMarks = @QuestionMarks,
                IsNegativeMarking = @IsNegativeMarking";

            string query = CRUD.Update("TestQuestions", cols);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", id);
            cmd.Parameters.AddWithValue("QuestionId", testQuestion.QuestionId);
            cmd.Parameters.AddWithValue("IsNegativeMarking", testQuestion.IsNegativeMarking);
            cmd.Parameters.AddWithValue("TestId", testQuestion.TestId);
            cmd.Parameters.AddWithValue("QuestionsId", testQuestion.QuestionId);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("TestQuestions");

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}
