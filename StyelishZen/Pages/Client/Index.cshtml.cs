using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using StyelishZen.Pages.Auth.Admin.Orders;

namespace StyelishZen.Pages.Client
{
    public class IndexModel : PageModel
    {
        //list for order items
        public List<OrderInfo> listOfOrders = new List<OrderInfo>();

        //add pagination
        public int page = 1; //default page
        public int totalPages = 0; //total number of pages
        private readonly int pageSize = 12; //number of items per page

        //contructor of appsettings.json

        private readonly string database;
        public IndexModel(IConfiguration configuration)
        {
            database = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public void OnGet()
        {
            //read the client id
            int clientId = HttpContext.Session.GetInt32("id") ?? 0;

            page = 1; //default page number
            //get the page number from the query string
            string? pageRequest = Request.Query["page"]; //query string parameter
            if (pageRequest != null)
            {
                //convert the pageRequest to an integer
                page = int.Parse(pageRequest);
            }
            else
            {
                page = 1; //default page number
            }

            //read all the orders from the database to the admin, and display them in a table form
            try
            {

                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    //sql quey to find total number of orders
                    string countOrders = @"SELECT COUNT(*) FROM orders
                                           WHERE clientId = @id";

                    //execute the query
                    using (SqlCommand cmd = new SqlCommand(countOrders, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@id", clientId);

                        //get the total number of orders
                        int totalOrders = (int)cmd.ExecuteScalar();
                        //calculate the total number of pages
                        totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);
                    }

                    //read all the items from the order table 
                    string query = @"SELECT * FROM orders
                                     WHERE clientId = @id       
                                     ORDER BY id DESC
                                     OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                    //execute the query
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@id", clientId);
                        cmd.Parameters.AddWithValue("@skip", (page - 1) * pageSize);
                        cmd.Parameters.AddWithValue("@pageSize", pageSize);
                        //read the data and store then in a list 
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            //read every and store them in a list
                            while (reader.Read())
                            {
                                OrderInfo order = new OrderInfo();
                                order.id = reader.GetInt32(0);
                                order.clientId = reader.GetInt32(1);
                                order.orderDate = reader.GetDateTime(2).ToString("yyyy-MM-dd");
                                order.shippingCost = reader.GetDecimal(3);
                                order.address = reader.GetString(4);
                                order.paymentMethod = reader.GetString(5);
                                order.paymentStatus = reader.GetString(6);
                                order.orderStatus = reader.GetString(7);
                                //get the order items for this order
                                order.orderItems = OrderInfo.getOrderItems(order.id);

                                //add the order to the list
                                listOfOrders.Add(order);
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
