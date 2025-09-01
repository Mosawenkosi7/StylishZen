using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace Shopping.Pages.Products.Accessories
{
    [BindProperties(SupportsGet = true)]
    public class AllAccessoriesModel : PageModel
    {
        private readonly string database;
        public AllAccessoriesModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }

        //create a list to store the products
        public List<Product> AccessoriesList = new List<Product>();
        //properties that bind the form data to the model
        public string? Search { get; set; }
        public string SubCategory { get; set; } = "all";

        public string Brand { get; set; } = "all";

        public string PriceRange { get; set; } = "all";

        //adding pagination properties
        public int page = 1; //default page number
        public int totalPages = 0;
        private readonly int pageSize = 8; //number of items per page
        public void OnGet()
        {
            page = 1; //set the page when the get method is called

            //read the page that user wants to see
            string? pageRequest = Request.Query["page"]; //query string parameter
                                                         //convert the pageRequest to an integer
            if (pageRequest != null)
            {
                page = int.Parse(pageRequest);
            }
            else
            {
                page = 1; //default page number
            }
            //connect to the database and retrieve the accessories based on the filters
            try
            {

                //connect to the database
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    //open the connection
                    connectDB.Open();

                    //query to count the total number of accessories based on the filters
                    string countQuery = @"SELECT COUNT(*) FROM catalogList cl 
                                          INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                          WHERE cp.categoryId = 3"; //categoryId for accessories is 3

                    countQuery += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";

                    //Price range filter
                    if (PriceRange.Equals("less500"))
                    {
                        countQuery += " AND cl.Price < 500";
                    }   
                    else if (PriceRange.Equals("500_1000"))
                    {
                        countQuery += " AND cl.Price >=500 AND cl.Price <=100";
                    }
                    else if (PriceRange.Equals("1000_2000"))
                    {
                        countQuery += " AND cl.Price >= 1000 AND cl.Price <=2000";
                    }
                    else if (PriceRange.Equals("above2000"))
                    {
                        countQuery += " AND cl.Price >= 2000";
                    }

                    //Brand filter
                    if (!Brand.Equals("all"))
                    {
                        countQuery += " AND cl.brand = @brand";
                    }

                    //Subcategory filter
                    if (!SubCategory.Equals("all"))
                    {
                        countQuery += " AND cp.item = @subcategory";
                    }

                    //execute this query to get the total number of products
                    using (SqlCommand countCmd = new SqlCommand(countQuery, connectDB))
                    {
                        countCmd.Parameters.AddWithValue("@search", "%" + Search + "%");
                        countCmd.Parameters.AddWithValue("@brand", Brand);
                        countCmd.Parameters.AddWithValue("@subcategory", SubCategory);
                        //get the total number of products
                        int totalProducts = (int)countCmd.ExecuteScalar();
                        //calculate the total number of pages
                        totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
                    }

                    //create a SQL command to retrieve the accessories
                    string query = @"SELECT * FROM catalogList cl 
                                     INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                     WHERE cp.categoryId = 3";
                    //Search filter
                    query += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";

                    //Price range filter
                    if (PriceRange.Equals("less500"))
                    {
                        query += " AND cl.Price < 500";
                    }
                    else if (PriceRange.Equals("500_1000"))
                    {
                        query += " AND cl.Price >=500 AND cl.Price <=100";
                    }
                    else if (PriceRange.Equals("1000_2000"))
                    {
                        query += " AND cl.Price >= 1000 AND cl.Price <=2000";
                    }
                    else if (PriceRange.Equals("above2000"))
                    {
                        query += " AND cl.Price >= 2000";
                    }

                    //Brand filter
                    if (!Brand.Equals("all"))
                    {
                        query += " AND cl.brand = @brand";
                    }

                    //Subcategory filter
                    if (!SubCategory.Equals("all"))
                    {
                        query += " AND cp.item = @subcategory";
                    }

                    //oder the items
                    query += " ORDER BY cl.id DESC  OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                    //create a SQL command with the query and the connection
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + Search + "%");
                        cmd.Parameters.AddWithValue("@brand", Brand);
                        cmd.Parameters.AddWithValue("@subcategory", SubCategory);
                        cmd.Parameters.AddWithValue("@skip", (page - 1) * pageSize); //calculate the number of rows to skip
                        cmd.Parameters.AddWithValue("@pageSize", pageSize); //set the number of rows to fetch
                        //read the data from the database and store it in a list of products
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            //check if there are any results
                            if (reader.HasRows)
                            {
                                //loop through the results and create a product for each row
                                while (reader.Read())
                                {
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
                                    AccessoriesList.Add(product);
                                }
                               
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                //log the error
                Console.WriteLine(ex.Message);
            }
        }
    }
}
