using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;

namespace MyApp.Namespace
{
    public class EditFriendPageModel : PageModel
    {
        private readonly IFriendsService _friendService;
        private readonly IAddressesService _addressService;
        private readonly IPetsService _petService;
        private readonly IQuotesService _quoteService;

        [BindProperty]
        public FriendIM Friend { get; set; }

        public EditFriendPageModel(
            IFriendsService friendsService,
            IAddressesService addressesService,
            IPetsService petsService,
            IQuotesService quotesService)
        {
            _friendService = friendsService;
            _addressService = addressesService;
            _petService = petsService;
            _quoteService = quotesService;
        }

        public IActionResult OnGet()
        {
            Guid.TryParse(Request.Query["id"], out Guid id);
            var result = _friendService.ReadFriendAsync(id, false).Result.Item;
            Friend = new FriendIM(result);
            return Page();
        }

        public IActionResult OnPostDeletePet(Guid petId)
        {
            System.Console.WriteLine("Delete Pet Invoked");
            var pet = Friend.Pets.FirstOrDefault(p => p.PetId == petId);
            if (pet != null)
                pet.StatusIM = StatusIM.Deleted;
            return Page();
        }

        public IActionResult OnPostDeleteQuote(Guid quoteId)
        {
            System.Console.WriteLine("Delete Quote Invoked");
            var quote = Friend.Quotes.FirstOrDefault(q => q.QuoteId == quoteId);
            if (quote != null)
                quote.StatusIM = StatusIM.Deleted;
            return Page();
        }

        public async Task<IActionResult> OnPostSave()
        {
            if (!ModelState.IsValid)
                return Page();

            var deletedPets = Friend.Pets.Where(p => p.StatusIM == StatusIM.Deleted).ToList();
            foreach (var pet in deletedPets)
                await _petService.DeletePetAsync(pet.PetId);

            var deletedQuotes = Friend.Quotes.Where(q => q.StatusIM == StatusIM.Deleted).ToList();
            foreach (var quote in deletedQuotes)
                await _quoteService.DeleteQuoteAsync(quote.QuoteId);

            var original = (await _friendService.ReadFriendAsync(Friend.FriendId, false)).Item;
            original = Friend.UpdateModel(original);

            if (original.Address != null && Friend.Address != null)
            {
                original.Address = Friend.Address.UpdateModel(original.Address);
                await _addressService.UpdateAddressAsync(new AddressCuDto(original.Address));
            }

            await _friendService.UpdateFriendAsync(new FriendCuDto(original));

            return RedirectToPage("/Items/ViewFriendPage", new { id = Friend.FriendId });
        }
    }

    public enum StatusIM { Unknown, Unchanged, Inserted, Modified, Deleted }

    public class FriendIM
    {
        public StatusIM StatusIM { get; set; }
        public Guid FriendId { get; set; }

        // ORIGINAL FIELDS — NO VALIDATION
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        // EDIT FIELDS — VALIDATED
        [Required(ErrorMessage = "First Name is required")] 
        public string editFirstName { get; set; }
        [Required(ErrorMessage = "Last Name is required")] 
        public string editLastName { get; set; }
        [Required(ErrorMessage = "Email is required")] 
        public string editEmail { get; set; }

        public AddressIM Address { get; set; }
        public List<PetIM> Pets { get; set; } = new();
        public List<QuoteIM> Quotes { get; set; } = new();

        public FriendIM() { }

        public FriendIM(IFriend model)
        {
            StatusIM = StatusIM.Unchanged;
            FriendId = model.FriendId;

            FirstName = editFirstName = model.FirstName;
            LastName = editLastName = model.LastName;
            Email = editEmail = model.Email;

            Address = model.Address != null ? new AddressIM(model.Address) : null;
            Pets = model.Pets?.Select(p => new PetIM(p)).ToList() ?? new List<PetIM>();
            Quotes = model.Quotes?.Select(q => new QuoteIM(q)).ToList() ?? new List<QuoteIM>();
        }

        public IFriend UpdateModel(IFriend model)
        {
            model.FirstName = editFirstName;
            model.LastName = editLastName;
            model.Email = editEmail;
            return model;
        }
    }

    public class AddressIM
    {
        public StatusIM StatusIM { get; set; }
        public Guid AddressId { get; set; }

        // ORIGINAL FIELDS — NO VALIDATION
        public string StreetAddress { get; set; }
        public int ZipCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        // EDIT FIELDS — VALIDATED
        [Required(ErrorMessage = "Street Address is required")] 
        public string editStreetAddress { get; set; }
        [Required(ErrorMessage = "Zip Code is required")] 
        public int? editZipCode { get; set; }
        [Required(ErrorMessage = "City is required")] 
        public string editCity { get; set; }
        [Required(ErrorMessage = "Country is required")] 
        public string editCountry { get; set; }

        public AddressIM() { }

        public AddressIM(IAddress model)
        {
            StatusIM = StatusIM.Unchanged;
            AddressId = model.AddressId;

            StreetAddress = editStreetAddress = model.StreetAddress;
            ZipCode = (int)(editZipCode = model.ZipCode);
            City = editCity = model.City;
            Country = editCountry = model.Country;
        }

        public IAddress UpdateModel(IAddress model)
        {
            model.StreetAddress = editStreetAddress;
            model.ZipCode = editZipCode ?? model.ZipCode;
            model.City = editCity;
            model.Country = editCountry;
            return model;
        }
    }

    public class PetIM
    {
        public StatusIM StatusIM { get; set; }
        public Guid PetId { get; set; }
        public string Name { get; set; }
        public AnimalKind Kind { get; set; }
        public AnimalMood Mood { get; set; }

        public PetIM() { }

        public PetIM(IPet model)
        {
            PetId = model.PetId;
            Name = model.Name;
            Kind = model.Kind;
            Mood = model.Mood;
            StatusIM = StatusIM.Unchanged;
        }
    }

    public class QuoteIM
    {
        public StatusIM StatusIM { get; set; }
        public Guid QuoteId { get; set; }
        public string QuoteText { get; set; }
        public string Author { get; set; }

        public QuoteIM() { }

        public QuoteIM(IQuote model)
        {
            QuoteId = model.QuoteId;
            QuoteText = model.QuoteText;
            Author = model.Author;
            StatusIM = StatusIM.Unchanged;
        }
    }
}