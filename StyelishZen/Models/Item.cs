namespace Shopping.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Label { get; set; } = "";
        public decimal Price { get; set; }
        public string FirstImage { get; set; } = "";
    }
}
