using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace Shopping.Pages.Products.Accessories
{
    public class IndexModel : PageModel
    {
        public Product item = new Product();

        //Connection string to the database
        private readonly string database;
        public IndexModel(IConfiguration configuration)
        {
            database = configuration.GetConnectionString("defaultConnection");
        }

        public void OnGet()
        {
            //read the query from the url string
            string? queryId = Request.Query["id"];

            //connect to database to fetch information
            try
            {
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    //officially connect to database
                    connectDB.Open();
                    //write a query to fetch 1 element that is selected based on the id of the item
                    string query = @"SELECT * FROM catalogList WHERE id = @id";

                    //execute the query using
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        //execute 
                        cmd.Parameters.AddWithValue("id", queryId);

                        //execute the query to read data
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            if (read.Read())
                            {
                                item.ProductId = read.GetInt32(0);
                                item.Brand = read.GetString(1);
                                item.Name = read.GetString(2);
                                item.Price = read.GetDecimal(3);
                                item.Description = read.GetString(4);
                                item.Img1 = read.GetString(5);
                                item.Img2 = read.GetString(6);
                                item.Img3 = read.GetString(7);
                                item.Img4 = read.GetString(8);
                            }
                        }
                    }
                   
                }
            }

            catch (Exception)
            {
                throw;
            }
        }
    
    }
}
