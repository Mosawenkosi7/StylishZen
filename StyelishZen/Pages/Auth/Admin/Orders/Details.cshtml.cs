using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;

namespace StyelishZen.Pages.Auth.Admin.Orders
{
    public class DetailsModel : PageModel
    {
        private readonly string database;
        public DetailsModel(IConfiguration configuration)
        {
            // Get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }

        public OrderInfo orderInfo = new OrderInfo();
        public User user = new User();

        public IActionResult OnGet(int id)
        {
            string paymentStatus = Request.Query["payment_status"];
            string orderStatus = Request.Query["order_status"];

            if (id < 1)
            {
                return RedirectToPage("/Auth/Admin/Orders/Index");
            }

            try
            {

                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    if (!string.IsNullOrEmpty(paymentStatus))
                    {
                        string updatePaymentStatus = "UPDATE orders SET paymentStatus = @paymentStatus WHERE id = @id";
                        using (SqlCommand cmd = new SqlCommand(updatePaymentStatus, connectDB))
                        {
                            cmd.Parameters.AddWithValue("@paymentStatus", paymentStatus);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (!string.IsNullOrEmpty(orderStatus))
                    {
                        string updateOrderStatus = "UPDATE orders SET orderStatus = @orderStatus WHERE id = @id";
                        using (SqlCommand cmd = new SqlCommand(updateOrderStatus, connectDB))
                        {
                            cmd.Parameters.AddWithValue("@orderStatus", orderStatus);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    string query = "SELECT * FROM Orders WHERE id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                orderInfo.id = reader.GetInt32(0);
                                orderInfo.clientId = reader.GetInt32(1);
                                orderInfo.orderDate = reader.GetDateTime(2).ToString("dd/MM/yyyy");
                                orderInfo.shippingCost = reader.GetDecimal(3);
                                orderInfo.address = reader.GetString(4);
                                orderInfo.paymentMethod = reader.GetString(5);
                                orderInfo.paymentStatus = reader.GetString(6);
                                orderInfo.orderStatus = reader.GetString(7);

                                orderInfo.orderItems = OrderInfo.getOrderItems(orderInfo.id);
                            }
                            else
                            {
                                return RedirectToPage("/Auth/Admin/Orders/Index");
                            }
                        }
                    }

                    string userQuery = "SELECT * FROM useraccount WHERE id = @clientId";

                    using (SqlCommand cmd = new SqlCommand(userQuery, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@clientId", orderInfo.clientId);

                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            if (read.Read())
                            {
                                user.Id = read.GetInt32(0);
                                user.Name = read.GetString(1);
                                user.LastName = read.GetString(2);
                                user.Email = read.GetString(3);
                                user.PhoneNumber = read.GetString(4);
                                user.Address = read.GetString(5);
                                user.Password = read.GetString(6);
                                user.CreatedAt = read.GetDateTime(7).ToString("dd/MM/yyyy");
                                user.Role = read.GetString(8);
                            }
                            else
                            {
                                return RedirectToPage("/Auth/Admin/Orders/Index");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return RedirectToPage("/Auth/Admin/Orders/Index");
            }

            return Page(); // everything loaded successfully
        }
    }
}
