namespace PatilDealership.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty; // BMW, Mercedes, Bugatti, Tata
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public string MainImage { get; set; } = string.Empty;
        public string GalleryImage1 { get; set; } = string.Empty;
        public string GalleryImage2 { get; set; } = string.Empty;
        public string GalleryImage3 { get; set; } = string.Empty;

        // Specs
        public string Engine { get; set; } = string.Empty;
        public string Power { get; set; } = string.Empty;
        public string Torque { get; set; } = string.Empty;
        public string ZeroToHundred { get; set; } = string.Empty;
        public string TopSpeed { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public string Drive { get; set; } = string.Empty;
        public string Fuel { get; set; } = string.Empty;
        public string Seats { get; set; } = string.Empty;
        public string BodyType { get; set; } = string.Empty;

        public string ModalId => $"carModal_{Id}";
    }
}