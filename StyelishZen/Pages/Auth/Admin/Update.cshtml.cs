using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Shopping.Models;
using System.ComponentModel.DataAnnotations;

namespace StyelishZen.Pages.Auth.Admin
{
    public class UpdateModel : PageModel
    {
        private readonly string database;

        public UpdateModel(IConfiguration configuration)
        {
            database = configuration.GetConnectionString("defaultConnection");
        }

        public Product product = new Product();

        [BindProperty]
        public int Id { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Brand Name must be entered")]
        public string Brand { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Name of product must be entered")]
        public string Name { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = "";

        //Image 1
        [BindProperty]
        public string? Image1FileName1 { get; set; }

        [BindProperty]
        public IFormFile? ImageFile1 { get; set; }

        //image 2
        [BindProperty]
        public string? Image1FileName2 { get; set; }

        [BindProperty]
        public IFormFile? ImageFile2 { get; set; }


        //image 3
        [BindProperty]
        public string? Image1FileName3 { get; set; }

        [BindProperty]
        public IFormFile? ImageFile3 { get; set; }


        //image 3
        [BindProperty]
        public string? Image1FileName4 { get; set; }

        [BindProperty]
        public IFormFile? ImageFile4 { get; set; }




        public void OnGet()
        {
            //we want to get to database to get data about certain product
            try
            {
                //read the id from url
                string? id = Request.Query["id"];

               
                //connect to database
                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    //open the connection
                    connectDB.Open();

                    //write a query select and item and store it somewhere 
                    string query = @"SELECT * FROM catalogList
                                     WHERE id = @id";

                    //execute the query 
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        //the returned product will only be 1
                        //read the items 1 by 1 
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            if (read.Read())
                            {

                                Id = read.GetInt32(0);
                                Brand = read.GetString(1);
                                Name = read.GetString(2);
                                Price = read.GetDecimal(3);
                                Description = read.GetString(4);
                                Image1FileName1 = read.GetString(5);
                                Image1FileName2 = read.GetString(6);
                                Image1FileName3 = read.GetString(7);
                                Image1FileName4 = read.GetString(8);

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

        public string errorMessage = "";
        public string successMessage = "";


        private IWebHostEnvironment webHostEnvironment;

        public UpdateModel(IWebHostEnvironment env)
        {
            webHostEnvironment = env;
        }

        public async Task<IActionResult> OnPostAsync()
        {

            //read the id from url
            string? id = Request.Query["id"];
            //check if all required values have been entered 
            if (!ModelState.IsValid)
            {
                errorMessage = "Ensure that all required fields have been entered";
                return Redirect($"/Auth/Admin/Update?id={id}");
            }


            ///success message 

            successMessage = "Data has been updated";


            //update database based on the information entered
            //suppose user does not select image 



            try
            {

                using (SqlConnection connctDB = new SqlConnection(database))
                {
                    connctDB.Open();

                    string query = @"UPDATE catalogList
                                     SET brand = @brand,
                                         itemName = @itemName,
                                         price = @price,
                                         itemDescription = @description,
                                         img1 = @newimage1,
                                         img2 = @newimage2,
                                         img3 = @newimage3,
                                         img4 = @newimage4
                                     WHERE id = @id";

                    // Save images asynchronously
                    string image1 = await ChangeImageAsync(Image1FileName1, ImageFile1);
                    string image2 = await ChangeImageAsync(Image1FileName2, ImageFile2);
                    string image3 = await ChangeImageAsync(Image1FileName3, ImageFile3);
                    string image4 = await ChangeImageAsync(Image1FileName4, ImageFile4);

                    //execute query 

                    using (SqlCommand cmd = new SqlCommand(query, connctDB))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@brand", Brand);
                        cmd.Parameters.AddWithValue("@itemName", Name);
                        cmd.Parameters.AddWithValue("@price", Price);
                        cmd.Parameters.AddWithValue("@description", Description);
                        cmd.Parameters.AddWithValue("@newimage1", image1);
                        cmd.Parameters.AddWithValue("@newimage2", image2);
                        cmd.Parameters.AddWithValue("@newimage3", image3);
                        cmd.Parameters.AddWithValue("@newimage4", image4);

                        cmd.ExecuteNonQuery();


                    }


                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return Redirect($"/Auth/Admin/Update?id={id}");
        }


        public async Task<string> ChangeImageAsync(string? imageNameDB, IFormFile? imageFile)
        {
            string? newImageNameDB = imageNameDB;

            if (imageFile != null)
            {
                newImageNameDB = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(imageFile.FileName);

                string imageFolder = Path.Combine(webHostEnvironment.WebRootPath, "media", "Catalog");
                string imageFullPath = Path.Combine(imageFolder, newImageNameDB);

                // Save new image asynchronously
                using (var stream = new FileStream(imageFullPath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Delete old image if it exists
                if (!string.IsNullOrEmpty(imageNameDB))
                {
                    string oldImageFullPath = Path.Combine(imageFolder, imageNameDB);
                    if (System.IO.File.Exists(oldImageFullPath))
                    {
                        System.IO.File.Delete(oldImageFullPath);
                    }
                }
            }

            return newImageNameDB ?? "";
        }


    }

}
