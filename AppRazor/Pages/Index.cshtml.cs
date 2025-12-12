using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Models.DTO;
using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppRazor.Pages;

public class IndexModel : PageModel
{
    readonly IAdminService _adminService;
    public ResponseItemDto<GstUsrInfoAllDto> GuestInfo { get; set; }

    public IndexModel(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        GuestInfo = await _adminService.GuestInfoAsync();
        return Page();
    }


}
