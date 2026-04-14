using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TestSystem.Base;
using TestSystem.Model;

namespace Maktab.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubjectController : ControllerBase
    {
        private readonly string connectionString;
        //private readonly IConfiguration config;
        public SubjectController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
            //config = configuration;
        }

        [HttpGet]
        public IActionResult Get()
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand("Select * From Subjects", sqlConnection);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            var subjects = new List<Subjects>();

            while (sqlDataReader.Read())
            {
                var sub = new Subjects();

                sub.Id = Convert.ToInt32(sqlDataReader["Id"]);
                sub.Code = sqlDataReader["Code"].ToString();  
                sub.Name = sqlDataReader["Name"].ToString();
                sub.IsActive = Convert.ToBoolean(sqlDataReader["IsActive"]);

                subjects.Add(sub);
            }
            return Ok(subjects);
        }
        [HttpPost]
        public IActionResult CreateSubjects(Subjects subject)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            string cols = " Code, Name, IsActive";
            string vals = " @Code, @Name, @IsActive";
            string query = CRUD.Insert("Subjects", cols, vals);
            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);

            sqlCommand.Parameters.AddWithValue("@Code", subject.Code);  
            sqlCommand.Parameters.AddWithValue("@Name", subject.Name);
            sqlCommand.Parameters.AddWithValue("@IsActive", subject.IsActive);

            int numRows = sqlCommand.ExecuteNonQuery();

            return Ok(numRows);
        }


        [HttpPut("{id:int}")]
        public IActionResult UpdateSubjects(int id, Subjects subject)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string cols = "Code = @Code, Name = @Name, IsActive = @IsActive";
                string query = CRUD.Update("Subjects", cols);

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("Id", id);
                    sqlCommand.Parameters.AddWithValue("Code", subject.Code);    
                    sqlCommand.Parameters.AddWithValue("Name", subject.Name);
                    sqlCommand.Parameters.AddWithValue("IsActive", subject.IsActive);

                    int numRows = sqlCommand.ExecuteNonQuery();
                    return Ok(numRows);
                }
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteSubjects(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = CRUD.Delete("Subjects"); 

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("Id", id);
                    int numRows = sqlCommand.ExecuteNonQuery();
                    return Ok(numRows);
                }
            }
        }

    }
}