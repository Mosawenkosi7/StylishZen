using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;
using StyelishZen.Pages.Auth.Admin.Orders;

namespace StyelishZen.Pages.Client
{
    public class DetailsModel : PageModel
    {
        public OrderInfo orderInfo = new OrderInfo();
        public User user = new User();

        private readonly string database;
        public DetailsModel(IConfiguration configuration)
        {
            database = configuration.GetConnectionString("defaultConnection") ?? "";
        }

        public IActionResult OnGet(int id)
        {
            int clientId = HttpContext.Session.GetInt32("id") ?? 0;


            if (id < 1)
            {
                return RedirectToPage("/Client/Index");
            }

            try
            {
                //string database = "Data Source=MOSAWENKOSI\\SQLEXPRESS03;Initial Catalog=Shop;Integrated Security=True;Encrypt=False";

                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    string query = @"SELECT * FROM Orders 
                                     WHERE id = @id AND clientId = @clientId";

                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@clientId", clientId);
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
                                return RedirectToPage("/Client/Index");
                            }
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return RedirectToPage("/Client/Index");
            }

            return Page(); // everything loaded successfully
        }
    }
}
