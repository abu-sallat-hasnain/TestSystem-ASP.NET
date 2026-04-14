using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestSubjectController : ControllerBase
    {
        private readonly string connectionString;

        public TestSubjectController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TestSubject", sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            var list = new List<TestSubject>();

            while (reader.Read())
            {
                var item = new TestSubject
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    TestId = Convert.ToInt32(reader["TestId"]),
                    SubjectId = Convert.ToInt32(reader["SubjectId"])
                };

                list.Add(item);
            }

            return Ok(list);
        }

        [HttpPost]
        public IActionResult Create(TestSubject testSubject)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Id, TestId, SubjectId";
            string vals = "@Id, @TestId, @SubjectId";
            string query = CRUD.Insert("TestSubject", cols, vals);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", testSubject.Id);
            cmd.Parameters.AddWithValue("TestId", testSubject.TestId);
            cmd.Parameters.AddWithValue("SubjectId", testSubject.SubjectId);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, TestSubject testSubject)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = @"TestId = @TestId,
                            SubjectId = @SubjectId";

            string query = CRUD.Update("TestSubject", cols);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", id);
            cmd.Parameters.AddWithValue("TestId", testSubject.TestId);
            cmd.Parameters.AddWithValue("SubjectId", testSubject.SubjectId);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("TestSubject");

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}
