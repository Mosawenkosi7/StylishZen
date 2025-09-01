using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Helpers;
using Shopping.Models;

namespace StyelishZen.Pages.Auth.Admin
{
    [RequiredAuth(RequiredRole = "admin")]
    public class ManageProductModel : PageModel
    {
        //connection string to the database
        private readonly string database;
        public ManageProductModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }
        //list that will store each product
        public List<Product> productList = new List<Product>();
        public void OnGet()
        {
            //we want to connect to database 
            try
            {

                //officially open the database 
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    //write a query that will display information we want 
                    string query = @"SELECT * FROM catalogList
                                     INNER JOIN categoryProduct ON categoryProduct.id = catalogList.itemCategory";

                    //Execute the query 
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        //read each item in database 
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            while (read.Read())
                            {
                                //create instance of product 
                                Product product = new Product();
                                product.ProductId = read.GetInt32(0);
                                product.Brand = read.GetString(1);
                                product.Name = read.GetString(2);
                                product.Price = read.GetDecimal(3);
                                product.Description = read.GetString(4);
                                product.Img1 = read.GetString(5);
                                product.Category = read.GetString(11);

                                productList.Add(product);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

