using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace Shopping.Pages.Products.Clothes
{
    [BindProperties(SupportsGet = true)]
    public class AllClothesModel : PageModel
    {

        private readonly string database;


        public AllClothesModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }

        //properties to that bind the data from the database to form
        public List<Product> ClothesList { get; set; } = new List<Product>();
        public string? Search { get; set; }

        public string Subcategory { get; set; } = "all"; // Default category

        public string Brand { get; set; } = "all"; // Default brand

        public string PriceRange { get; set; } = "all"; // Default price range

        //pagination functionality
        public int page = 1; // Default page number
        public int totalPages =0; // Total number of pages
        private readonly int pageSize = 8; // Number of items per page
        public void OnGet()
        {
            page = 1; // Default page number
            //get the page number from the query string
            string? pageRequest = Request.Query["page"]; // Query string parameter
            if (pageRequest != null) {
                //convert the pageRequest to an integer
                page = int.Parse(pageRequest);
            }
            else
            {
                page = 1; // Default page number
            }
            //connect to the database and get all clothes
            try
            {
                //store connection string to connect to the database
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    //query to count the total number of clothes based on the filters
                    string countQuery = @"SELECT COUNT(*) FROM catalogList cl 
                                          INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                          WHERE cp.categoryId = 2"; //categoryId for clothes is 2
                    countQuery += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";
                    //based on price range
                    if (PriceRange.Equals("less700"))
                    {
                        countQuery += " AND cl.Price < 700";
                    }
                    else if (PriceRange.Equals("700_1500"))
                    {
                        countQuery += " AND cl.Price >= 700 AND cl.Price <=1500";
                    }
                    else if (PriceRange.Equals("1500_2100"))
                    {
                        countQuery += " AND cl.Price >= 1500 AND cl.Price <=2100";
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

                    //sucategory filter
                    if (!Subcategory.Equals("all"))
                    {
                        countQuery += " AND cp.item = @subcategory";
                    }

                    //Execute the count query to get the total number of products
                    using (SqlCommand countCommand = new SqlCommand(countQuery, connectDB))
                    {
                        countCommand.Parameters.AddWithValue("@search", "%" + Search + "%");
                        countCommand.Parameters.AddWithValue("@brand", Brand);
                        countCommand.Parameters.AddWithValue("@subcategory", Subcategory);
                        // Execute the command and get the total number of products
                        int totalProducts = (int)countCommand.ExecuteScalar();
                        // Calculate total pages
                        totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
                    }


                    //write query to get all clothes
                    string query = @"SELECT * FROM catalogList cl 
                                     INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                     WHERE cp.categoryId = 2"; 
                    query += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";
                    //based on price range
                    if (PriceRange.Equals("less700"))
                    {
                        query += " AND cl.Price < 700";
                    }
                    else if (PriceRange.Equals("700_1500"))
                    {
                        query += " AND cl.Price >= 700 AND cl.Price <=1500";
                    }
                    else if (PriceRange.Equals("1500_2100"))
                    {
                        query += " AND cl.Price >= 1500 AND cl.Price <=2100";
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

                    //sucategory filter
                    if (!Subcategory.Equals("all"))
                    {
                        query += " AND cp.item = @subcategory";
                    }
                    // Add pagination to the query
                    query += " ORDER BY cl.id DESC OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY;";

                    using (SqlCommand command = new SqlCommand(query, connectDB))
                    {
                        command.Parameters.AddWithValue("@search", "%" + Search + "%");
                        command.Parameters.AddWithValue("@brand", Brand);
                        command.Parameters.AddWithValue("@subcategory", Subcategory);
                        command.Parameters.AddWithValue("@skip", (page - 1) * pageSize); // Calculate the number of rows to skip
                        command.Parameters.AddWithValue("@pageSize", pageSize); // Number of rows to fetch
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //create instance of Product model and fill it with data from the database
                                Product product = new Product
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
                                //add the product to the list
                                ClothesList.Add(product);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions appropriately
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
    }
}
