using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace StyelishZen.Pages.Auth
{
    public class ForgetPasswordModel : PageModel
    {

        private readonly string database;
        public ForgetPasswordModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }

        public void OnGet()
        {
        }

        public string errorMessage = "";
        public string successMessage = "";
        //checks if the email exist
        public bool emailExist = false;
        [BindProperty]
        [Required(ErrorMessage = "Email must be entered")]
        public string Email { get; set; } = "";


        public void OnPostVerifyEmail()
        {
            if (Email.IsNullOrEmpty())
            {
                errorMessage = "Email is required to search for your account";
                return;
            }


            //connect to database
            try
            {
                //reference database 

                using (SqlConnection connectDB = new SqlConnection(database))
                {

                    //open database
                    connectDB.Open();
                    //write a query to fetch everything from database 
                    string query = @"SELECT * FROM useraccount
                                     WHERE email = @email";

                    //execute the query 
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@email", Email);

                        //store the returned values somewhere 
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            if (read.Read())
                            {
                                //we want to remove
                                emailExist = true;

                            }
                            else
                            {
                                errorMessage = "Your search did not return any results. Please try again with other information.";
                                return;
                            }
                        }
                    }
                }
            }
            catch
            {
                errorMessage = "An error has occurred, try again after few minutes";
            }
        }

        [BindProperty]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Password must match")]
        public string ConfirmPassword { get; set; } = "";

        //add OnPost method that will update the password in the database
        public void OnPostUpdatePassword()  //assumptions is that email is verified 
        {
            //we need to check if all required fields have been entered 
            if (Password.IsNullOrEmpty() || ConfirmPassword.IsNullOrEmpty())
            {
                errorMessage = "Ensure that all inputs have been entered correctly";
                return;
            }

            //check if passwords are the same 
            if (Password != ConfirmPassword)
            {
                errorMessage = "Passwords must match";
                return;
            }
            //connect to database 
            try
            {
                //reference database 

                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    //encrypt password 
                    var passworsHasherFun = new PasswordHasher<IdentityUser>();
                    string hashedPassword = passworsHasherFun.HashPassword(new IdentityUser(), Password);

                    //write query that will update password
                    string query = @"UPDATE useraccount
                                     set userpassword = @newpassword";

                    //execute the query
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@newpassword", hashedPassword);
                        cmd.ExecuteNonQuery();

                    }
                }

                successMessage = "Password has been successfully changed";
            }
            catch
            {
                errorMessage = "Error occurred in the second form";
            }
        }

    }
}

