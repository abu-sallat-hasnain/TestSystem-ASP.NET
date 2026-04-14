using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CandidateController : ControllerBase
    {
        private readonly string connectionString;

        public CandidateController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

       
        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM Candidate", sqlConnection);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            var candidates = new List<Candidate>();

            while (sqlDataReader.Read())
            {
                var candidate = new Candidate
                {
                    Id = int.Parse(sqlDataReader["Id"].ToString()),
                    Name = sqlDataReader["Name"].ToString(),
                    Age = int.Parse(sqlDataReader["Age"].ToString()),
                    Contact = sqlDataReader["Contact"].ToString(),
                    Email = sqlDataReader["Email"].ToString()
                };
                candidates.Add(candidate);
            }

            return Ok(candidates);
        }

        [HttpPost]
        public IActionResult CreateCandidate(Candidate candidate)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = " Name, Age, Contact, Email";
            string vals = " @Name, @Age, @Contact, @Email";
            string query = CRUD.Insert("Candidate", cols, vals);

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            sqlCommand.Parameters.AddWithValue("Name", candidate.Name);
            sqlCommand.Parameters.AddWithValue("Age", candidate.Age);
            sqlCommand.Parameters.AddWithValue("Contact", candidate.Contact);
            sqlCommand.Parameters.AddWithValue("Email", candidate.Email);

            int numRows = sqlCommand.ExecuteNonQuery();
            return Ok(numRows);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateCandidate(int id, Candidate candidate)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Name = @Name, Age = @Age, Contact = @Contact, Email = @Email";
            string query = CRUD.Update("Candidate", cols);

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            sqlCommand.Parameters.AddWithValue("Id", id);
            sqlCommand.Parameters.AddWithValue("Name", candidate.Name);
            sqlCommand.Parameters.AddWithValue("Age", candidate.Age);
            sqlCommand.Parameters.AddWithValue("Contact", candidate.Contact);
            sqlCommand.Parameters.AddWithValue("Email", candidate.Email);

            int numRows = sqlCommand.ExecuteNonQuery();
            return Ok(numRows);
        }

    
        [HttpDelete("{id:int}")]
        public IActionResult DeleteCandidate(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("Candidate");

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            sqlCommand.Parameters.AddWithValue("Id", id);
            int numRows = sqlCommand.ExecuteNonQuery();
            return Ok(numRows);
        }
    }
}
