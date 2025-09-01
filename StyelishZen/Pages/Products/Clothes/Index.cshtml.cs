using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace Shopping.Pages.Products.Clothes
{
    public class IndexModel : PageModel
    {

        private readonly string database;
        public IndexModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }

        public string SelectedSize { get; set; } = "";
        public Product item { get; set; } = new Product();
        public void OnGet()
        {
            //get the id from the query 
            string? queryId = Request.Query["id"];

            //open the database and fetch some information 
            try
            {
               
                //officially connect to the database 
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    //query that fecthes items from database 
                    string query = @"SELECT * FROM catalogList 
                                     WHERE id = @id";

                    //execute the query
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("id", queryId);

                        //read the data from database 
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
