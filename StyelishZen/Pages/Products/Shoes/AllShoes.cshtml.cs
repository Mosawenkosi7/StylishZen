using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace Shopping.Pages.Products.Shoes
{
    [BindProperties(SupportsGet =true)]
    public class AllShoesModel : PageModel
    {

        //connection string 
        private readonly string database;
        public AllShoesModel(IConfiguration configuration)
        {
            database = configuration.GetConnectionString("DefaultConnection");
        }
        public List<Product> ShoesList { get; set; } = new List<Product>();

        public string? Search { get; set; } 

        public string Subcateory { get; set; } = "all"; // Default category

        public string Brand { get; set; } = "all"; // Default brand

        public string PriceRange { get; set; } = "all"; // Default price range

        //pagination 
        public int page = 1; // Default page number
        public int totalPages = 0; // Total number of pages
        private readonly int pageSize = 8; // Number of items per page
        public void OnGet()
        {
            page = 1; // Default page number
            //get the page number from the query string
            string? pageRequest = Request.Query["page"]; // Query string parameter
            if(pageRequest != null)
            {
                //convert the pageRequest to an integer
                page = int.Parse(pageRequest);
            }
            else
            {
                page = 1; // Default page number
            }

            try
            {
                //stro connection string to connect to the database
                //string database = "Data Source=MOSAWENKOSI\\SQLEXPRESS03;Initial Catalog=Shop;Integrated Security=True;Encrypt=False";

                //officially connect to the database
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    //query to count the total number of shoes based on the filters
                    string countQuery = @"SELECT COUNT(*) FROM catalogList cl 
                                          INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                          WHERE cp.categoryId = 1"; //categoryId for shoes is 1
                    countQuery += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";
                    //based on price range
                    if (PriceRange.Equals("less600"))
                    {
                        countQuery += " AND cl.Price < 600";
                    }
                    else if (PriceRange.Equals("600_1100"))
                    {
                        countQuery += " AND cl.Price >= 600 AND cl.Price <=1100";
                    }
                    else if (PriceRange.Equals("1100_2100"))
                    {
                        countQuery += " AND cl.Price >= 1100 AND cl.Price <=2100";
                    }
                    else if (PriceRange.Equals("above2100"))
                    {
                        countQuery += " AND cl.Price >= 2100";
                    }

                    //brand filter
                    if (!Brand.Equals("all"))
                    {
                        countQuery += " AND cl.brand = @brand";
                    }

                    //category filter
                    if (!Subcateory.Equals("all"))
                    {
                        countQuery += " AND cp.item = @subCategory";
                    }

                    //create a command to execute the query
                    using (SqlCommand countCommand = new SqlCommand(countQuery, connectDB))
                    {
                        countCommand.Parameters.AddWithValue("@search", $"%{Search}%");
                        countCommand.Parameters.AddWithValue("@brand", Brand);
                        countCommand.Parameters.AddWithValue("@subCategory", Subcateory);
                        //execute the command and get the total number of products
                        int totalProducts = (int)countCommand.ExecuteScalar();
                        //calculate the total number of pages
                        totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
                    }

                    //write query to get all shoes
                    string query = @"SELECT * FROM catalogList cl 
                                    INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                    WHERE cp.categoryId = 1";

                    query += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";
                    //based on price range
                    if (PriceRange.Equals("less600"))
                    {
                        query += " AND cl.Price < 600";
                    }
                    else if (PriceRange.Equals("600_1100"))
                    {
                        query += " AND cl.Price >= 600 AND cl.Price <=1100";
                    }
                    else if (PriceRange.Equals("1100_2100"))
                    {
                        query += " AND cl.Price >= 1100 AND cl.Price <=2100";
                    }
                    else if (PriceRange.Equals("above2100"))
                    {
                        query += " AND cl.Price >= 2100";
                    }

                    //brand filter
                    if (!Brand.Equals("all"))
                    {
                        query += " AND cl.brand = @brand";
                    }

                    //category filter
                    if (!Subcateory.Equals("all"))
                    {
                        query += " AND cp.item = @subCategory";
                    }

                    //add pagination to the query
                    query += " ORDER BY cl.id DESC OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                    //create a command to execute the query
                    using (SqlCommand command = new SqlCommand(query, connectDB))
                    {
                        command.Parameters.AddWithValue("@search", $"%{Search}%");
                        command.Parameters.AddWithValue("@brand", Brand);
                        command.Parameters.AddWithValue("@subCategory", Subcateory);
                        command.Parameters.AddWithValue("@skip", (page - 1) * pageSize); // Calculate the number of rows to skip
                        command.Parameters.AddWithValue("@pageSize", pageSize); // Set the number of rows to fetch
                        //execute the command and read the data
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //create a new product object and populate it with data from the database
                                var product = new Models.Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    Brand = reader.GetString(1),
                                    Name = reader.GetString(2),
                                    Price = reader.GetDecimal(3),
                                    Description = reader.GetString(4),
                                    Img1 = reader.GetString(5),
                                    Img2 = reader.GetString(6),
                                    Category = reader.GetString(7)
                                };
                                ShoesList.Add(product);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions, such as logging the error or displaying a message
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}
