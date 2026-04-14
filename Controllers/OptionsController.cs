using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace TestSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OptionsController : ControllerBase
    {
        private readonly string connectionString;

        public OptionsController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Options", sqlConnection);
            SqlDataReader reader = cmd.ExecuteReader();

            var list = new List<Options>();

            while (reader.Read())
            {
                var option = new Options
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    QuestionId = Convert.ToInt32(reader["QuestionId"]),
                    OptionText = reader["OptionText"].ToString(),
                    IsCorrect = Convert.ToBoolean(reader["IsCorrect"])
                };

                list.Add(option);
            }

            return Ok(list);
        }

        [HttpPost]
        public IActionResult Create(Options option)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "QuestionId, OptionText, IsCorrect";
            string vals = "@QuestionId, @OptionText, @IsCorrect";
            string query = CRUD.Insert("Options", cols, vals);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("QuestionId", option.QuestionId);
            cmd.Parameters.AddWithValue("OptionText", option.OptionText);
            cmd.Parameters.AddWithValue("IsCorrect", option.IsCorrect);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Options option)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = "QuestionId = @QuestionId, OptionText = @OptionText, IsCorrect = @IsCorrect";
            string query = CRUD.Update("Options", cols);

            SqlCommand cmd = new SqlCommand(query, sqlConnection);

            cmd.Parameters.AddWithValue("Id", id);
            cmd.Parameters.AddWithValue("QuestionId", option.QuestionId);
            cmd.Parameters.AddWithValue("OptionText", option.OptionText);
            cmd.Parameters.AddWithValue("IsCorrect", option.IsCorrect);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string query = CRUD.Delete("Options");

            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            cmd.Parameters.AddWithValue("Id", id);

            int rows = cmd.ExecuteNonQuery();
            return Ok(rows);
        }
    }
}
