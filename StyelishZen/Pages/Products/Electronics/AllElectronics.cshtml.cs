using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace Shopping.Pages.Products.Electronics
{
    //biinding the form to the model
    [BindProperties(SupportsGet = true)]
    public class AllElectronicsModel : PageModel
    {
        //connection string to the database
        private readonly string database;
        public AllElectronicsModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }

        //properties that bind the form
        public string? Search { get; set; }

        public string Subcategory { get; set; } = "all";

        public string Brand { get; set; } = "all";

        public string PriceRange { get; set; } = "all";

        //create a list to store the products
        public List<Product> ElectronicsList { get; set; } = new List<Product>();

        //add pagination properties 
        public int page = 1; //default page number
        public int totalPages = 0;
        private readonly int pageSize = 8; //number of items per page
        public void OnGet()
        {
            page = 1; //default page number
            //read the page that user wants to see
            string? pageRequest = Request.Query["page"]; //query string parameter

            if(pageRequest != null)
            {
                page = int.Parse(pageRequest);
            }
            else
            {
               page = 1; //default page number
            }


            //connect to the database and fetch the products based on the filters
            try
            {
                //create a connection to the database
                using (SqlConnection connectDB = new SqlConnection(database))
                {

                    connectDB.Open();
                           
                    //query to calculate number of products
                    string countQuery = @"SELECT COUNT(*) FROM catalogList cl 
                                        INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                        WHERE cp.categoryId = 4";
                    //search filter
                    countQuery += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";

                    //price range filter
                    if (PriceRange.Equals("less1000"))
                    {
                        countQuery += " AND cl.Price < 1000";
                    }
                    else if (PriceRange.Equals("1000_3000"))
                    {
                        countQuery += " AND cl.Price >= 1000 AND cl.Price <= 3000";
                    }
                    else if (PriceRange.Equals("3000_6000"))
                    {
                        countQuery += " AND cl.Price >= 3000 AND cl.Price <= 6000";
                    }
                    else if (PriceRange.Equals("above6000"))
                    {
                        countQuery += " AND cl.Price >= 6000";
                    }

                    //brand filter
                    if (!Brand.Equals("all"))
                    {
                        countQuery += " AND cl.brand = @brand";
                    }

                    //subcategory filter
                    if (!Subcategory.Equals("all"))
                    {
                        countQuery += " AND cp.item = @subcategory";
                    }

                    //create a command to execute the query
                    using (SqlCommand countCommand = new SqlCommand(countQuery, connectDB))
                    {
                        //add parameters to the query
                        countCommand.Parameters.AddWithValue("@search", "%" + Search + "%");
                        countCommand.Parameters.AddWithValue("@brand", Brand);
                        countCommand.Parameters.AddWithValue("@subcategory", Subcategory);
                        //execute the command and get the total number of products
                        int totalProducts = (int)countCommand.ExecuteScalar();
                        //calculate the total number of pages
                        totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
                    }



                    //query to count the total number of products based on the filters
                    //update the query to include pagination
                    string query = @"SELECT * FROM catalogList cl 
                                    INNER JOIN categoryProduct cp ON cl.itemCategory = cp.id
                                    WHERE cp.categoryId = 4";

                    //search filter
                    query += " AND (cl.itemName LIKE @search OR cl.brand LIKE @search)";

                    //price range filter
                    if (PriceRange.Equals("less1000"))
                    {
                        query += " AND cl.Price < 1000";
                    }
                    else if (PriceRange.Equals("1000_3000"))
                    {
                        query += " AND cl.Price >= 1000 AND cl.Price <= 3000";
                    }
                    else if (PriceRange.Equals("3000_6000"))
                    {
                        query += " AND cl.Price >= 3000 AND cl.Price <= 6000";
                    }
                    else if (PriceRange.Equals("above6000"))
                    {
                        query += " AND cl.Price >= 6000";
                    }

                    //brand filter
                    if (!Brand.Equals("all"))
                    {
                        query += " AND cl.brand = @brand";
                    }

                    //subcategory filter
                    if (!Subcategory.Equals("all"))
                    {
                        query += " AND cp.item = @subcategory";
                    }

                    //pagination
                    query += " ORDER BY cl.id DESC OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                    
                    //calculate the number of items to skip based on the page number and page size

                    //execute the query
                    using (SqlCommand command = new SqlCommand(query, connectDB))
                        {
                            //calculate the number of items to skip based on the page number and page size
                                
                            //add parameters to the query
                            command.Parameters.AddWithValue("@search", "%" + Search + "%");
                            command.Parameters.AddWithValue("@brand", Brand);
                            command.Parameters.AddWithValue("@subcategory", Subcategory);

                            int skip = (page - 1) * pageSize;
                            command.Parameters.AddWithValue("@skip", skip);
                            command.Parameters.AddWithValue("@pageSize", pageSize);
                            //execute the command and read the data
                    using (SqlDataReader reader = command.ExecuteReader())
                            {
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
                                    //add the product to the list
                                    ElectronicsList.Add(product);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //log the error
                    Console.WriteLine(ex.Message);
                    //show an error message to the user
                    ModelState.AddModelError(string.Empty, "An error occurred while fetching products. Please try again later.");
                }
        }
    }
}
