using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Models.DTO;
using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppRazor.Namespace
{
    public class ListOfFriendsPageModel : PageModel
    {
        //https://localhost:7062/Studies/Model/Search?pagenr=1&search=
        readonly IFriendsService _service = null;
        public List<IFriend> Friends { get; set; }
        public int NrOfFriends { get; set; }
        [BindProperty]
        public bool UseSeeds { get; set; } = true;

        //Pagination
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int PresentPages { get; set; } = 0;

        [BindProperty]
        public string SearchFilter { get; set; }
        
        public ListOfFriendsPageModel(IFriendsService friendsService)
        {
            _service = friendsService;
        }
        public async Task<IActionResult> OnGetAsync(string pagenr, string search)
        {

            //Read a QueryParameter
            if (int.TryParse(pagenr, out int _pagenr))
            {
                ThisPageNr = _pagenr;
            }

            SearchFilter = Request.Query["search"];

            //Use the Service
            var resp = await _service.ReadFriendsAsync(UseSeeds, false, SearchFilter,ThisPageNr, PageSize);

            Friends = resp.PageItems;
            NrOfFriends = resp.DbItemsCount;

            //Pagination
            UpdatePagination(resp.DbItemsCount);

            return Page();
        }

        public async Task<IActionResult> OnPostSearch()
        {
            //Use the Service
            var resp = await _service.ReadFriendsAsync(UseSeeds, false, SearchFilter,ThisPageNr, PageSize);
            Friends = resp.PageItems;
            NrOfFriends = resp.DbItemsCount;

            //Pagination
            UpdatePagination(resp.DbItemsCount);

            //Page is rendered as the postback is part of the form tag
            return Page();
        }

        private void UpdatePagination(int nrOfItems)
        {
            //Pagination
            NrOfPages = (int)Math.Ceiling((double)nrOfItems / PageSize);
            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);
            PresentPages = Math.Min(3, NrOfPages);
        }

    }
}
