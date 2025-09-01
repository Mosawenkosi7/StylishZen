using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using StyelishZen.Models;
using System.ComponentModel.DataAnnotations;

namespace StyelishZen.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly string database;
        private readonly IEmailSender _sender;

        public RegisterModel(IConfiguration configuration, IEmailSender sender)
        {
            database = configuration.GetConnectionString("defaultConnection");
            _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        }

        [BindProperty]
        [Required(ErrorMessage = "First Name is Required")]
        public string Name { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Last Name is Required")]
        public string Surname { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Email Address is Required"), EmailAddress]
        public string Email { get; set; } = "";

        [BindProperty]
        [MinLength(10, ErrorMessage = "Phone number must be 10 digits")]
        [MaxLength(10, ErrorMessage = "Phone number must be 10 digits")]
        public string? PhoneNumber { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, ErrorMessage = "Password must be between 5 and 50 characters", MinimumLength = 5)]
        public string Password { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Password must be confirmed")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = "";

        public string successMessage = "";
        public string errorMessage = "";

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                errorMessage = "PLEASE🙏🏾 ensure that all required fields have been entered";
                return Page();
            }

            PhoneNumber ??= "";

            try
            {
                using (SqlConnection connectB = new SqlConnection(database))
                {
                    connectB.Open();

                    var passwordHasher = new PasswordHasher<IdentityUser>();
                    string encryptedPassword = passwordHasher.HashPassword(new IdentityUser(), Password);

                    string query = @"INSERT INTO useraccount(firstname, lastname, email, phonenumber, shippingaddress, userpassword, role)
                                     VALUES (@firstname, @lastname, @email, @phonenumber, @shippingaddress, @userpassword, 'client')";

                    using (SqlCommand cmd = new SqlCommand(query, connectB))
                    {
                        cmd.Parameters.AddWithValue("@firstname", Name);
                        cmd.Parameters.AddWithValue("@lastname", Surname);
                        cmd.Parameters.AddWithValue("@email", Email);
                        cmd.Parameters.AddWithValue("@phonenumber", PhoneNumber);
                        cmd.Parameters.AddWithValue("@shippingaddress", Address);
                        cmd.Parameters.AddWithValue("@userpassword", encryptedPassword);

                        cmd.ExecuteNonQuery();
                    }
                }

                // send confirmation email
                await _sender.SendEmailAsync(Email, "Registration successful", $"Hello {Name}, your account has been created successfully.");

                // clear inputs
                Name = Surname = Email = Address = Password = ConfirmPassword = string.Empty;
                PhoneNumber = string.Empty;
                ModelState.Clear();
                successMessage = "Account has been created SUCCESSFULLY🛒 check confirmation email";
            }
            catch (Exception ex)
            {
                errorMessage = "An error occurred: " + ex.Message;
            }

            return Page();
        }
    }
}
