using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;

namespace StyelishZen.Pages.Auth
{
    public class LogInModel : PageModel
    {
        private readonly string database;
        public LogInModel(IConfiguration configuration)
        {
            // Initialize the database connection string
            database = configuration.GetConnectionString("DefaultConnection");
        }
        [BindProperty]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = "";
        public void OnGet()
        {
        }
        public string errorMessage = "";
        public void OnPost()
        {

            //check if required items have been given first

            if (!ModelState.IsValid)
            {
                errorMessage = "Ensure that required items are correct";
                return;
            }
            try
            {

                //connect to database 
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    //open the connection
                    connectDB.Open();

                    //query to fetch data from database based on email input 

                    string query = @"SELECT * FROM useraccount
                                     WHERE email = @email";

                    //execute the query
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@email", Email);

                        //check if the email matches with what user have entered
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            if (read.Read())
                            {
                                int id = read.GetInt32(0);
                                string firstName = read.GetString(1);
                                string lastName = read.GetString(2);
                                string email = read.GetString(3);
                                string phoneNumber = read.GetString(4);
                                string address = read.GetString(5);
                                string encryptedPassword = read.GetString(6);
                                string createdAt = read.GetDateTime(7).ToString("dd/MMMM/yyyy");
                                string role = read.GetString(8);

                                //check if the password matches the password saved
                                var passwordHasher = new PasswordHasher<IdentityUser>();

                                var result = passwordHasher.VerifyHashedPassword(new IdentityUser(), encryptedPassword, Password);

                                if (result == PasswordVerificationResult.Success ||
                                    result == PasswordVerificationResult.SuccessRehashNeeded)
                                {
                                    //add session data
                                    HttpContext.Session.SetInt32("id", id);
                                    HttpContext.Session.SetString("name", firstName);
                                    HttpContext.Session.SetString("surname", lastName);
                                    HttpContext.Session.SetString("email", email);
                                    HttpContext.Session.SetString("createdAt", createdAt);
                                    HttpContext.Session.SetString("role", role);
                                    HttpContext.Session.SetString("address", address);

                                    Response.Redirect("/");
                                }
                                else
                                {
                                    errorMessage = "Enter correct password";
                                }

                                //RedirectToPage("/Index");
                            }
                            else
                            {
                                errorMessage = "Email not found";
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
