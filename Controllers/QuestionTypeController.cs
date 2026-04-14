using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [Route("api/[controller]")]
    public class QuestionTypeController : ControllerBase
    {
        private readonly string connectionString;

        public QuestionTypeController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM QuestionType", sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            var types = new List<QuestionType>();

            while (reader.Read())
            {
                var type = new QuestionType
                {
                    Id = int.Parse(reader["Id"].ToString()),
                    Name = reader["Name"].ToString()
                };

                types.Add(type);
            }

            return Ok(types);
        }

        [HttpPost]
        public IActionResult Create(QuestionType type)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Id, Name";
            string vals = "@Id, @Name";
            string query = CRUD.Insert("QuestionType", cols, vals);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", type.Id);
            cmd.Parameters.AddWithValue("Name", type.Name);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, QuestionType type)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "Name = @Name";
            string query = CRUD.Update("QuestionType", cols);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);
            cmd.Parameters.AddWithValue("Name", type.Name);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

   
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("QuestionType");

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}
