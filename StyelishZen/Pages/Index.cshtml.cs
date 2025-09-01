using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StyelishZen.Pages
{
    public class IndexModel : PageModel
    {
        //list that will store the elements fro database 
        public List<ProductItems> productCategory = new List<ProductItems>();

        private readonly string database;
        public IndexModel(IConfiguration configuration)
        {
            database = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
            try
            {
                //connect to database
                //string database = "Data Source=stylishzen-server.database.windows.net;Initial Catalog=Shop;Persist Security Info=True;User ID=stylishzen-server-admin;Password=Mosamsiza@7;Trust Server Certificate=True";

                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    string query = @"SELECT * FROM categoryProduct";

                    //execute the query 
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        //read the data and then store them inside the list
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            while (read.Read())
                            {
                                var category = new ProductItems();

                                category.Id = read.GetInt32(0);
                                category.Name = read.GetString(1);
                                category.Image = read.GetString(2);
                                category.ForeignId = read.GetInt32(3);

                                //add them to list 
                                productCategory.Add(category);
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

    public class ProductItems
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Image { get; set; } = "";
        public int ForeignId { get; set; }
    }
}

