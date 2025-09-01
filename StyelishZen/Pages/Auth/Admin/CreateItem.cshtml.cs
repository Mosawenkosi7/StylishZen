using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Shopping.Helpers;
using System.ComponentModel.DataAnnotations;

namespace StyelishZen.Pages.Auth.Admin
{
    [RequiredAuthAttribute(RequiredRole = "admin")]
    public class CreateItemModel : PageModel
    {

        //connection string to the database
        private readonly string database;
        public CreateItemModel(IConfiguration configuration)
        {
            //get the connection string from the configuration
            database = configuration.GetConnectionString("defaultConnection");
        }

        [BindProperty]
        [Required(ErrorMessage = "Product Brand is required")]
        public string Brand { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Product Name is required")]
        public string ItemName { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Category of product is required")]
        public int ProductId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Product Description is required")]
        public string Description { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "First Image is required")]
        public IFormFile Image1 { get; set; }

        [BindProperty]
        public IFormFile? Image2 { get; set; } //image 2 can be null

        [BindProperty]
        public IFormFile? Image3 { get; set; }

        [BindProperty]
        public IFormFile? Image4 { get; set; }

        public List<SelectListItem> productCategoryList { get; } = new List<SelectListItem>()
        {
            new SelectListItem{Value="1",Text="Sneakers"},
            new SelectListItem{Value="2",Text="Laceup"},
            new SelectListItem{Value="3",Text="Slides"},
            new SelectListItem{Value="4",Text="Boots"},
            new SelectListItem{Value="5",Text="T-shirt"},
            new SelectListItem{Value="6",Text="Dress"},
            new SelectListItem{Value="7",Text="Trousers"},
            new SelectListItem{Value="8",Text="Hoodies"},
            new SelectListItem{Value="9",Text="Jewellery"},
            new SelectListItem{Value="10",Text="Fragrance"},
            new SelectListItem{Value="11",Text="Belts"},
            new SelectListItem{Value="12",Text="Purse"},
            new SelectListItem{Value="13",Text="Audio"},
            new SelectListItem{Value="14",Text="Laptop"},
            new SelectListItem{Value="15",Text="Smartphones"},
            new SelectListItem{Value="16",Text="Camera"},
        };

        public string errorMessage = "";
        public string successMessage = "";

        private IWebHostEnvironment webHostEnviroment;

        public CreateItemModel(IWebHostEnvironment env)
        {
            webHostEnviroment = env; //save to global variable, use this to find path 
        }

        public void OnGet() { }

        public async Task OnPostAsync()
        {
            string imageFolder = webHostEnviroment.WebRootPath + "/media/Catalog";
            if (!ModelState.IsValid || Image1 == null)
            {
                errorMessage = "Ensure that all fields have been entered";
                return;
            }
            // Image 1 (Required)
            string newImage1Name = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(Image1.FileName);

            string image1FullPath = Path.Combine(imageFolder, newImage1Name);
            using (var stream = System.IO.File.Create(image1FullPath))
            {
                await Image1.CopyToAsync(stream);
            }

            // Image 2 (Optional)
            string newImage2Name = "";
            if (Image2 != null)
            {
                newImage2Name = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(Image2.FileName);
                string image2FullPath = Path.Combine(imageFolder, newImage2Name);
                using (var stream = System.IO.File.Create(image2FullPath))
                {
                    await Image2.CopyToAsync(stream);
                }
            }
            else
            {
                newImage2Name = "";
            }

            //image 3 (optional)
            string newImage3Name = "";
            if (Image3 != null)
            {
                //get image name 
                newImage3Name += DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(Image3.FileName);
                //get full path of image 
                string image3FullPath = Path.Combine(imageFolder, newImage3Name);
                using (var stream = System.IO.File.Create(image3FullPath))
                {
                    await Image3.CopyToAsync(stream);
                }
            }
            else
            {
                newImage3Name = "";
            }

            string newImage4Name = "";
            if (Image4 != null)
            {
                //get image name 
                newImage4Name += DateTime.Now.ToString("yyyyMMddHHmmssfff");

                //get the extension of image 
                newImage4Name += Path.GetExtension(Image4.FileName);

                //get full path
                string image4FullPath = Path.Combine(imageFolder, newImage4Name);
                using (var stream = System.IO.File.Create(image4FullPath))
                {
                    await Image4.CopyToAsync(stream);
                }
            }
            else
            {
                newImage4Name = "";
            }



            try
            {

                using (SqlConnection connectDB = new SqlConnection(database))
                {
                    connectDB.Open();

                    string query = @"INSERT INTO catalogList(brand,itemName,price,itemDescription,img1,img2,img3,img4,itemCategory)
                             VALUES (@brand,@itemname,@price,@itemdescription,@img1,@img2,@img3,@img4,@itemcategory)";
                    using (SqlCommand cmd = new SqlCommand(query, connectDB))
                    {
                        if (int.TryParse(ProductId.ToString(), out int productIdInt))
                        {
                            cmd.Parameters.AddWithValue("@brand", Brand);
                            cmd.Parameters.AddWithValue("@itemname", ItemName);
                            cmd.Parameters.AddWithValue("@price", Price);
                            cmd.Parameters.AddWithValue("@itemdescription", Description);
                            cmd.Parameters.AddWithValue("@img1", newImage1Name);
                            cmd.Parameters.AddWithValue("@img2", newImage2Name);
                            cmd.Parameters.AddWithValue("@img3", newImage3Name);
                            cmd.Parameters.AddWithValue("@img4", newImage4Name);
                            cmd.Parameters.AddWithValue("@itemcategory", productIdInt);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                successMessage = "Product has been added to database";
            }
            catch (Exception ex)
            {
                errorMessage = "Error occurred: " + ex.Message;
            }

            Brand = string.Empty;
            ItemName = string.Empty;
            Price = 0;
            Description = string.Empty;

            ModelState.Clear();
        }

    }
}

