namespace Shopping.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string Brand { get; set; } = "";

        public string Name { get; set; } = "";

        public decimal Price { get; set; }

        public string Description { get; set; } = "";

        public string Img1 { get; set; } = "";

        public string Img2 { get; set; } = "";

        public string Img3 { get; set; } = "";

        public string Img4 { get; set; } = "";


        public string Category { get; set; } = "";

        public int CategoryId { get; set; } 

    }
}
