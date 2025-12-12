using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Namespace
{
    public enum CountryEnum { Sweden, Norway, Denmark, Finland }
    public class FriendsAndPetsPageModel : PageModel
    {
        readonly IAdminService _adminService;
        public ResponseItemDto<GstUsrInfoAllDto> GuestInfo { get; set; }

        [BindProperty]
        public CountryEnum? SelectedCountry { get; set; }
        public String SelectedCountryString { get; set; }
        public IEnumerable<CountryInfo> FriendsAndPetsGroupJoin { get; set; } = new List<CountryInfo>();


        public FriendsAndPetsPageModel(IAdminService adminService)
        {
            _adminService = adminService;           
        }
        public async Task<IActionResult> OnGetAsync()
        {
            GuestInfo = await _adminService.GuestInfoAsync();


            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            GuestInfo = await _adminService.GuestInfoAsync();

            var nrPets = GuestInfo.Item.Pets.ToList();
            var nrFriends = GuestInfo.Item.Friends.ToList();

            FriendsAndPetsGroupJoin = nrFriends.Join(nrPets,
                friends => new { friends.City, friends.Country},
                pets => new { pets.City, pets.Country},
                (f, p) => new CountryInfo
                {
                    Country = f.Country,
                    City = f.City,
                    FriendCount = f.NrFriends,
                    PetCount = p.NrPets
                }).Where(c => c.Country != null && c.City != null).Where(c => c.Country == SelectedCountry.ToString());
            
            return Page();
        }


    }

    public class CountryInfo
    {
        public string Country { get; set; }
        public string City { get; set; }
        public int FriendCount { get; set; }
        public int PetCount { get; set; }
    }
}
