using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Namespace
{
    public class FriendsByCountryPageModel : PageModel
    {
        readonly IAdminService _adminService;
        public ResponseItemDto<GstUsrInfoAllDto> GuestInfo { get; set; }
        public int SwedenCount { get; set; } 
        public int NorwayCount { get; set; }
        public int DenmarkCount { get; set; }
        public int FinlandCount { get; set; }

        public FriendsByCountryPageModel(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            GuestInfo = await _adminService.GuestInfoAsync();

                SwedenCount = GuestInfo.Item.Friends
                    .Where(f => f.Country == "Sweden" && f.City == null)
                    .Select(f => f.NrFriends)
                    .FirstOrDefault(); // returns 0 if no match

                NorwayCount  = GuestInfo.Item.Friends
                    .Where(f => f.Country == "Norway" && f.City == null)
                    .Select(f => f.NrFriends)
                    .FirstOrDefault();

                DenmarkCount = GuestInfo.Item.Friends
                    .Where(f => f.Country == "Denmark" && f.City == null)
                    .Select(f => f.NrFriends)
                    .FirstOrDefault();

                FinlandCount = GuestInfo.Item.Friends
                    .Where(f => f.Country == "Finland" && f.City == null)
                    .Select(f => f.NrFriends)
                    .FirstOrDefault();

            return Page();
        }

    }
}
