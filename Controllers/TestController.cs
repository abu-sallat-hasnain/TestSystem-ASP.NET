using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        private readonly string connectionString;

        public TestController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        
        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM Test", sqlConnection);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            var tests = new List<Test>();

            while (sqlDataReader.Read())
            {
                var test = new Test
                {
                    Id = int.Parse(sqlDataReader["Id"].ToString()),
                    Name = sqlDataReader["Name"].ToString(),
                    Venue = sqlDataReader["Venue"].ToString(),
                    TestDate = DateTime.Parse(sqlDataReader["TestDate"].ToString()),
                    QuestionMarks = int.Parse(sqlDataReader["QuestionMarks"].ToString()),
                    IsNegativeMarking = (bool)sqlDataReader["IsNegativeMarking"],
                    TotalMarks = int.Parse(sqlDataReader["TotalMarks"].ToString()),
                    Description = sqlDataReader["Description"].ToString(),
                    Duration = sqlDataReader["Duration"].ToString()
                };
                tests.Add(test);
            }

            return Ok(tests);
        }

        [HttpPost]
        public IActionResult CreateTest(Test test)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = " Name, Venue, TestDate, QuestionMarks, IsNegativeMarking, TotalMarks, Description, Duration";
            string vals = " @Name, @Venue, @TestDate, @QuestionMarks, @IsNegativeMarking, @TotalMarks, @Description, @Duration";
            string query = CRUD.Insert("Test", cols, vals);

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            sqlCommand.Parameters.AddWithValue("Name", test.Name);
            sqlCommand.Parameters.AddWithValue("Venue", test.Venue);
            sqlCommand.Parameters.AddWithValue("TestDate", test.TestDate);
            sqlCommand.Parameters.AddWithValue("QuestionMarks", test.QuestionMarks);
            sqlCommand.Parameters.AddWithValue("IsNegativeMarking", test.IsNegativeMarking);
            sqlCommand.Parameters.AddWithValue("TotalMarks", test.TotalMarks);
            sqlCommand.Parameters.AddWithValue("Description", test.Description);
            sqlCommand.Parameters.AddWithValue("Duration", test.Duration);

            int numRows = sqlCommand.ExecuteNonQuery();
            return Ok(numRows);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateTest(int id, Test test)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Name = @Name, Venue = @Venue, TestDate = @TestDate, QuestionMarks = @QuestionMarks, " +
                          "IsNegativeMarking = @IsNegativeMarking, TotalMarks = @TotalMarks, Description = @Description, Duration = @Duration";

            string query = CRUD.Update("Test", cols);

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            sqlCommand.Parameters.AddWithValue("Id", id);
            sqlCommand.Parameters.AddWithValue("Name", test.Name);
            sqlCommand.Parameters.AddWithValue("Venue", test.Venue);
            sqlCommand.Parameters.AddWithValue("TestDate", test.TestDate);
            sqlCommand.Parameters.AddWithValue("QuestionMarks", test.QuestionMarks);
            sqlCommand.Parameters.AddWithValue("IsNegativeMarking", test.IsNegativeMarking);
            sqlCommand.Parameters.AddWithValue("TotalMarks", test.TotalMarks);
            sqlCommand.Parameters.AddWithValue("Description", test.Description);
            sqlCommand.Parameters.AddWithValue("Duration", test.Duration);

            int numRows = sqlCommand.ExecuteNonQuery();
            return Ok(numRows);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteTest(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("Test");

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            sqlCommand.Parameters.AddWithValue("Id", id);
            int numRows = sqlCommand.ExecuteNonQuery();
            return Ok(numRows);
        }
    }
}
