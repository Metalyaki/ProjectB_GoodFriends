using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services.Interfaces;

namespace AppRazor.Namespace
{
    public class ListOfFriendsPageModel : PageModel
    {

        readonly IFriendsService _friendsService = null;
        public List<csFriend> Friends { get; set; } = new List<csFriend>();

        //Pagination
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 5;

        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int PresentPages { get; set; } = 0;
        
        public ListOfFriendsPageModel(IFriendsService friendsService)
        {
            _friendsService = friendsService;
        }
        public async Task<IActionResult> OnGet(string pagenr)
        {
            //Read a QueryParameter
            if (int.TryParse(pagenr, out int _pagenr))
            {
                ThisPageNr = _pagenr;
            }

            //Pagination
            NrOfPages = (int) Math.Ceiling((double)_friendsService.NrOfQuotes() / PageSize);
            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages-1, ThisPageNr + 1);
            PresentPages = Math.Min(3, NrOfPages);

            //Use the Service
            Friends = await _friendsService.ReadFriendsAsync(ThisPageNr, PageSize);

            return Page();
        }

    }
}
