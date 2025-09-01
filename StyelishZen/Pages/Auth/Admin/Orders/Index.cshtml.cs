using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace StyelishZen.Pages.Auth.Admin.Orders
{
    public class IndexModel : PageModel
    {

        //connection string to the database
        private readonly string database;
        public IndexModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }


        //list for order items
        public List<OrderInfo> listOfOrders = new List<OrderInfo>();

        //add pagination
        public int page = 1; //default page
        public int totalPages = 0; //total number of pages
        private readonly int pageSize = 12; //number of items per page

        public void OnGet()
        {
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
                    string countOrders = "SELECT COUNT(*) FROM orders";

                    //execute the query
                    using (SqlCommand cmd = new SqlCommand(countOrders, connectDB))
                    {
                        //get the total number of orders
                        int totalOrders = (int)cmd.ExecuteScalar();
                        //calculate the total number of pages
                        totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);
                    }

                    //read all the items from the order table 
                    string query = @"SELECT * FROM orders
                                     ORDER BY id DESC
                                     OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                    //execute the query
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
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

    public class OrderItemsInfo
    {
        public int id;
        public int orderId;
        public int itemId;
        public int quantity;
        public decimal price;

        public Product product = new Product();
    }

    public class OrderInfo
    {
        public int id;
        public int clientId;
        public string orderDate;
        public decimal shippingCost;
        public string address;
        public string paymentMethod;
        public string paymentStatus;
        public string orderStatus;

        public List<OrderItemsInfo> orderItems = new List<OrderItemsInfo>();

        public static List<OrderItemsInfo> getOrderItems(int orderId)
        {
            List<OrderItemsInfo> items = new List<OrderItemsInfo>();

            // Logic to fetch orders from the database
            try
            {
                //string to point to database
                string database = "Data Source=MOSAWENKOSI\\SQLEXPRESS03;Initial Catalog=Shop;Integrated Security=True;Encrypt=False";
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    //read all the items from the orderItems table
                    string orderItemsQuery = @"SELECT orderItems.*, catalogList.* FROM orderItems, catalogList
                                               WHERE orderItems.orderId = @orderId AND orderItems.itemId = catalogList.id";

                    //execute the query 
                    using (SqlCommand cmd = new SqlCommand(orderItemsQuery, connectDB))
                    {

                        cmd.Parameters.AddWithValue("@orderId", orderId);
                        //read the data and store then in a list 
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            while (read.Read())
                            {
                                OrderItemsInfo item = new OrderItemsInfo();
                                item.id = read.GetInt32(0);
                                item.orderId = read.GetInt32(1);
                                item.itemId = read.GetInt32(2);
                                item.quantity = read.GetInt32(3);
                                item.price = read.GetDecimal(4);

                                item.product.ProductId = read.GetInt32(5);
                                item.product.Brand = read.GetString(6);
                                item.product.Name = read.GetString(7);
                                item.product.Price = read.GetDecimal(8);
                                item.product.Description = read.GetString(9);
                                item.product.Img1 = read.GetString(10);
                                item.product.Img2 = read.GetString(11);
                                item.product.Img3 = read.GetString(12);
                                item.product.Img4 = read.GetString(13);
                                item.product.CategoryId = read.GetInt32(14);

                                items.Add(item);

                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }




            return items;
        }
    }
}

