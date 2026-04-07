using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using OnlineExaminationSystemDraft.Models;

namespace OnlineExaminationSystemDraft.Pages
{
    public class UserRegistrationModel : PageModel
    {
        [BindProperty]
        public UserModel? UserAccount { get; set; }
        
        public IActionResult OnGet()
        {
            return Page();
        }
        public IActionResult OnPost()
        {
           
            if (!ModelState.IsValid)
            {

                return Page();
            }
            
             return RedirectToPage("Index");
        }
    }
}
