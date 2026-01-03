using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace MyApp.Namespace
{
    public class ViewFriendPageModel : PageModel
    {
        readonly IFriendsService _friendsService;

        public IFriend Friend { get; set; }

        public ViewFriendPageModel(IFriendsService friendService)
        {
            _friendsService = friendService;
        }

        public async Task<IActionResult> OnGet()
        {
            Guid _friendId = Guid.Parse(Request.Query["id"]);
            Friend = (await _friendsService.ReadFriendAsync(_friendId, false)).Item;

            return Page();

        }
    }
}
