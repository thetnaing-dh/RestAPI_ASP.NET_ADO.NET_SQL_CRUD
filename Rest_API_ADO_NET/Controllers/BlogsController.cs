using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rest_API_ADO_NET.ViewModels;
using System.Data.SqlClient;
using System.Reflection.Metadata;

namespace Rest_API_ADO_NET.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController : ControllerBase
    {
        private readonly string _connectionString = "Server=.;Database=TrainingBatch5;User Id=sa;Password=23032106;TrustServerCertificate=True;";

        [HttpGet]
        public IActionResult GetBlog()
        {
            List<BlogViewModel> blogs = new List<BlogViewModel>();

            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT * FROM Tbl_Blog WHERE DeleteFlag = 0";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                blogs.Add(new BlogViewModel
                {
                    Id = Convert.ToInt32(reader["BlogId"]),
                    Title = reader["BlogTitle"].ToString(),
                    Author = reader["BlogAuthor"].ToString(),
                    Content = reader["BlogContent"].ToString()                 
                });
            }
            connection.Close();

            return Ok(blogs);
        }

        [HttpPost]
        public IActionResult CreateBlog(BlogViewModel blog)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = $@"INSERT INTO Tbl_Blog (BlogTitle, BlogAuthor, BlogContent, DeleteFlag) 
                            VALUES ('{blog.Title}', '{blog.Author}', '{blog.Content}', 0)";
            SqlCommand command = new SqlCommand(query, connection);
            int resutl = command.ExecuteNonQuery();

            connection.Close();

            return Ok(resutl > 0 ? "Insertion Successful." : "Insertion Failed.");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBlog(int id, BlogViewModel blog)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string checkQuery = $"SELECT COUNT(1) FROM Tbl_Blog WHERE BlogId = {id} AND DeleteFlag = 0";
            SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
            int exists = (int)checkCommand.ExecuteScalar();

            if (exists == 0)
            {
                connection.Close();
                return NotFound($"Blog with ID {id} not found.");
            }

            string query = $@"UPDATE Tbl_Blog SET 
                            BlogTitle = '{blog.Title}', 
                            BlogAuthor = '{blog.Author}', 
                            BlogContent = '{blog.Content}' 
                            WHERE BlogId = {id}";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Title", blog.Title);
            command.Parameters.AddWithValue("@Author", blog.Author);
            command.Parameters.AddWithValue("@Content", blog.Content);
            int result = command.ExecuteNonQuery();

            connection.Close();

            return Ok(result > 0 ? "Updation Successful." : "Updation Failed.");
        }

        [HttpPatch("{id}")]
        public IActionResult PatchBlog(int id, BlogViewModel blog)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string checkQuery = $"SELECT COUNT(1) FROM Tbl_Blog WHERE BlogId = {id} AND DeleteFlag = 0";
            SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
            int exists = (int)checkCommand.ExecuteScalar();
            if (exists == 0)
            {
                connection.Close();
                return NotFound($"Blog with ID {id} not found.");
            }

            string conditions = "";
            if (blog.Title != null)
            {
                conditions += $"BlogTitle = '{blog.Title}', ";
            }
            if (blog.Author != null)
            {
                conditions += $"BlogAuthor = '{blog.Author}', ";
            }
            if (blog.Content != null)
            {
                conditions += $"BlogContent = '{blog.Content}', ";
            }

            if (conditions.Length == 0)
            {
                return BadRequest("No fields to update!");
            }           
            
            string query = $"UPDATE Tbl_Blog SET {conditions.TrimEnd(',', ' ')} WHERE BlogId = {id}";
            SqlCommand command = new SqlCommand(query, connection);

            int result = command.ExecuteNonQuery();          

            connection.Close();

            return Ok(result > 0 ? "Updating Successful." : "Updating Failed.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBlog(int id)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string checkQuery = $"SELECT COUNT(1) FROM Tbl_Blog WHERE BlogId = {id} AND DeleteFlag = 0";
            SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
            int exists = (int)checkCommand.ExecuteScalar();
            if (exists == 0)
            {
                connection.Close();
                return NotFound($"Blog with ID {id} not found.");
            }

            string query = $"UPDATE Tbl_Blog SET DeleteFlag = 1 WHERE BlogId = {id}";
            SqlCommand command = new SqlCommand(query, connection);
            int result = command.ExecuteNonQuery();

            return Ok(result > 0 ? "Deletion Successful." : "Deletion Failed.");
        }
    }
}
