using ButtaLoveMVC.Models;
using ButtaLoveMVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ButtaLoveMVC.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager) : Controller
    {

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromBody]RegisterViewModel vModel)
        {
            //ALSO ADD GIT IGNORE/FIX GITSHIT
            if(ModelState.IsValid)
            {
                AppUser user = new()
                {
                    Email = vModel.Email,
                    UserName = vModel.Email,
                    PhoneNumber = vModel.PhoneNumber,
                    BirthMonth = vModel.BirthMonth,
                    BirthDay = vModel.BirthDay,
                    FirstName = vModel.FirstName,
                    LastName = vModel.LastName
                };

               IdentityResult result = await _userManager.CreateAsync(user, vModel.Password);

                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: true);

                    // Return JSON instead of a Redirect
                    return Json(new
                    {
                        success = true,
                        redirectUrl = Url.Action("Index", "Home", new { area = "Customer" })
                    });
                }

                //add any errors to modelstate
                foreach(var err in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
            }

            return View(vModel);
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
