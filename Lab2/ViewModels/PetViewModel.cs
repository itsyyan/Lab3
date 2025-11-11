// ViewModels/PetViewModel.cs
using System.Windows.Input;
using PetProfileApp.Models;
using Application = Microsoft.Maui.Controls.Application;


namespace PetProfileApp.ViewModels
{
    public class PetViewModel : BaseViewModel
    {
        private Pet _pet;
        public Pet Pet
        {
            get => _pet;
            set => SetProperty(ref _pet, value);
        }

        public ICommand AdoptCommand { get; }

        public PetViewModel()
        {
            Pet = new Pet
            {
                Name = "Robin",
                Breed = "Otter",
                AgeText = "1 year old",
                Address = "3B, Lorong 88, Taman Permain, 96000 Sibu, Sarawak",
                PetImage = "otter2.jpg",
                OwnerImage = "owner.jpg",
                OwnerName = "Suno",
                Description = "Hi! Robin the Otter is simply a tiny tornado of fur, wrinkles, and endless charm! He likes Fish so Muchh"
            };

            AdoptCommand = new Command(OnAdopt);
        }

        private async void OnAdopt()
        {
            // Example action: show a simple alert. In a pure ViewModel you'd use a service.
            await Application.Current.MainPage.DisplayAlert("Adoption", $"You clicked Adopt for {Pet.Name}!", "OK");

        }
    }
}
