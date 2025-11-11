// Models/Pet.cs
namespace PetProfileApp.Models
{
    public class Pet
    {
        public string Name { get; set; } = "";
        public string Breed { get; set; } = "";
        public string AgeText { get; set; } = "";
        public string Address { get; set; } = "";
        public string PetImage { get; set; } = "";   // image filename in Resources/Images
        public string OwnerImage { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
