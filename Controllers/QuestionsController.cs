using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly string connectionString;

        public QuestionsController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Questions", sqlConnection);
            SqlDataReader reader = cmd.ExecuteReader();

            var list = new List<Questions>();

            while (reader.Read())
            {
                var question = new Questions
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Statement = reader["Statement"].ToString(),
                    TestSubjectID = Convert.ToInt32(reader["TestSubjectID"]),
                    QuestionTypeId = Convert.ToInt32(reader["QuestionTypeId"])
                };

                list.Add(question);
            }

            return Ok(list);
        }

        [HttpPost]
        public IActionResult Create(Questions question)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Statement, TestSubjectID, QuestionTypeId";
            string vals = "@Statement, @TestSubjectID, @QuestionTypeId";
            string query = CRUD.Insert("Questions", cols, vals);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Statement", question.Statement);
            cmd.Parameters.AddWithValue("TestSubjectID", question.TestSubjectID);
            cmd.Parameters.AddWithValue("QuestionTypeId", question.QuestionTypeId);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Questions question)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Statement = @Statement, TestSubjectID = @TestSubjectID, QuestionTypeId = @QuestionTypeId";
            string query = CRUD.Update("Questions", cols);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", id);
            cmd.Parameters.AddWithValue("Statement", question.Statement);
            cmd.Parameters.AddWithValue("TestSubjectID", question.TestSubjectID);
            cmd.Parameters.AddWithValue("QuestionTypeId", question.QuestionTypeId);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("Questions");

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}
