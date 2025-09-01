using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;
using System.ComponentModel.DataAnnotations;

namespace Shopping.Pages.Products
{
    public class CartModel : PageModel
    {

        //connection string to the database
        private readonly string database;

        public CartModel(IConfiguration configuration)
        {
            database = configuration.GetConnectionString("defaultConnection");
        }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your Full Address.")]
        public string Address { get; set; } = "";

        [BindProperty]
        public string PaymentMethod { get; set; } = "";


        public decimal subtotal = 0;
        public decimal shippingCost = 250;
        public decimal total = 0;


        //function that converts cookies into a dictionary - it returns a dictionary
        public Dictionary<string,int> getItemsDictionary()
        {
            //this will store value key value pairs
            Dictionary<string, int> items = new Dictionary<string, int>();

            //read the cookies values
            string cookieValue = Request.Cookies["shopping_cart"] ?? "";

            //check if the cookie is empty
            if (cookieValue != null)
            {
                //slit the cookie value by (-) which will create an array of strings
                string[] cookieValues = cookieValue.Split("-");

                //loop through each value, if the value appears twice, then add it to the dictionary
                for(int i = 0; i < cookieValues.Length; i++)
                {
                    string itemId = cookieValues[i];
                    if (items.ContainsKey(itemId))
                    {
                        items[itemId] += 1; //increment the quantity for the item
                    }
                    else
                    {
                        items.Add(itemId, 1); 
                    }
                }

            }
            return items;
        }

        //list that will store orderItems so that they can reflect to the database 
        public List<OrderItem> orderItems = new List<OrderItem>();

        public void OnGet()
        {
            // First, handle any actions (add/reduce/delete)
            string? action = Request.Query["action"];
            string? productId = Request.Query["id"];

            if (action != null && productId != null)
            {
                // Get current items from cookie
                var items = getItemsDictionary();

                // Check if we need to handle the action
                if (action == "add")
                {
                    // If item exists, increment; if not, add with quantity 1
                    if (items.ContainsKey(productId))
                    {
                        items[productId] += 1;
                    }
                    else
                    {
                        items.Add(productId, 1);
                    }
                }
                else if (action == "reduce" && items.ContainsKey(productId))
                {
                    items[productId] -= 1;
                    if (items[productId] <= 0)
                    {
                        items.Remove(productId);
                    }
                }
                else if (action == "delete" && items.ContainsKey(productId))
                {
                    items.Remove(productId);
                }

                // Update the cookie with the modified items
                if (items.Count > 0)
                {
                    List<string> cookieItems = new List<string>();
                    foreach (var item in items)
                    {
                        for (int i = 0; i < item.Value; i++)
                        {
                            cookieItems.Add(item.Key);
                        }
                    }
                    string newCookieValue = string.Join("-", cookieItems);
                    Response.Cookies.Append("shopping_cart", newCookieValue);
                }
                else
                {
                    // If no items left, clear the cookie
                    Response.Cookies.Delete("shopping_cart");
                }

                // Redirect to the same page without query parameters to prevent resubmission
                Response.Redirect("/Products/Cart");
                return;
            }

            // Now get the items for display (this will read the updated cookie)
            var displayItems = getItemsDictionary();

            
            try
            {
                using (SqlConnection connection = new SqlConnection(database))
                {
                    connection.Open();
                    string query = "SELECT * FROM catalogList WHERE id = @ProductId";

                    foreach (var item in displayItems)
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ProductId", item.Key);
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    OrderItem orderItem = new OrderItem();
                                    orderItem.product.ProductId = reader.GetInt32(0);
                                    orderItem.product.Brand = reader.GetString(1);
                                    orderItem.product.Name = reader.GetString(2);
                                    orderItem.product.Price = reader.GetDecimal(3);
                                    orderItem.product.Description = reader.GetString(4);
                                    orderItem.product.Img1 = reader.GetString(5);
                                    orderItem.product.Img2 = reader.GetString(6);
                                    orderItem.product.Img3 = reader.GetString(7);
                                    orderItem.product.Img4 = reader.GetString(8);
                                    orderItem.quantity = item.Value;
                                    orderItem.totalPrice = orderItem.product.Price * item.Value;

                                    orderItems.Add(orderItem);
                                    subtotal += orderItem.totalPrice;
                                    if (subtotal < 900)
                                    {
                                        total = subtotal + shippingCost;
                                    }
                                    else
                                    {
                                        total =subtotal;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error connecting to the database: " + ex.Message);
            }

            Address = HttpContext.Session.GetString("address") ?? "";
        }


        //success and error messages
        public string successMessage = "";
        public string errorMessage = "";

        //ON POST METHOD
        public void OnPost()
        {
            //get the user id who is logged in
            int userId = HttpContext.Session.GetInt32("id") ?? 0;


            //get the cookie dictionary
            var itemsDictionary = getItemsDictionary();

            // Check if cart is empty FIRST
            if (itemsDictionary.Count < 0)
            {
                errorMessage = "Your cart is empty, please add items to your cart before proceeding.";
                return;
            }

            if (userId < 1)
            {
                Response.Redirect("/Auth/LogIn");
                return;
            }
            //check if all the required values have been given 
            if (!ModelState.IsValid)
            {
                errorMessage = "Ensure that all required items are correct";
                OnGet(); // Reload the cart data for display
                return;
            }

          

           

           

            //save the order to the database
            try
            {

                //connect to the database
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    //open the connection
                    connectDB.Open();

                    //variable to store the order id
                    int newOrderId = 0;

                    //query to insert order into the database
                    string insertOrder = @"INSERT INTO orders(clientId, orderDate,shippingFee, deliveryAddress, paymentMethod,paymentStatus, orderStatus)
                                   OUTPUT INSERTED.id 
                                   VALUES (@userId, CURRENT_TIMESTAMP, @shippingFee, @address,@paymentMethod, 'pending', 'created') ";

                    //execute the query 
                    using (SqlCommand cmd = new SqlCommand(insertOrder, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@shippingFee", shippingCost);
                        cmd.Parameters.AddWithValue("@address", Address);  // Fixed typo: was @addrress
                        cmd.Parameters.AddWithValue("@paymentMethod", PaymentMethod);
                        newOrderId = (int)cmd.ExecuteScalar(); //get the new order id
                    }

                    //query to insert order items into the database
                    string sqlItem = @"INSERT INTO orderItems(orderId, itemId,quantity, itemPrice)
                               VALUES (@newOrderId, @itemId, @quantity, @unitPrice)";

                    //loop through each item in the dictionary and insert into the database
                    foreach (var item in itemsDictionary)
                    {
                        int quantity = item.Value;
                        string itemId = item.Key;
                        decimal unitPrice = getItemPrice(itemId);

                        using (SqlCommand cmd = new SqlCommand(sqlItem, connectDB))
                        {
                            cmd.Parameters.AddWithValue("@newOrderId", newOrderId);
                            cmd.Parameters.AddWithValue("@itemId", itemId);
                            cmd.Parameters.AddWithValue("@quantity", quantity);
                            cmd.Parameters.AddWithValue("@unitPrice", unitPrice);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    successMessage = "Your order has been successfully placed!";
                    Response.Cookies.Delete("shopping_cart"); //clear the cart cookie after successful order
                }
            }
            catch (Exception ex)
            {
                errorMessage = "An error occurred while processing your order: " + ex.Message;
                OnGet(); // Reload the cart data for display
                return;
            }
        }


        private decimal getItemPrice(string itemId)
        {
            decimal price = 0;
            using (SqlConnection connection = new SqlConnection(database))
            {
                connection.Open();
                string query = "SELECT price FROM catalogList WHERE id = @ProductId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", itemId);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            price = reader.GetDecimal(0);
                        }
                        else
                        {
                            // Handle case where item is not found
                            price = 0; // or throw an exception, or return a default value
                        }
                    }
                }
            }
            return price;
        }
    }

    public class OrderItem
    {
        public Product product = new Product();
        public int quantity { get; set; } = 0;

        //public decimal totalPrice => product.Price * quantity;
        public decimal totalPrice = 0; 
    }
}
