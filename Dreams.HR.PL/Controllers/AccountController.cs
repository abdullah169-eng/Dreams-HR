using Dreams.HR.DAL.Model;
using Dreams.HR.PL.Helper;
using Dreams.HR.PL.Models.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace Dreams.HR.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        #region Home
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        #endregion
        #region SignUp
        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.UserName);
                if (user == null)
                {
                    user = await _userManager.FindByEmailAsync(model.Email);
                    if (user == null)
                    {
                        user = new ApplicationUser
                        {
                            Email = model.Email,
                            UserName = model.UserName,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            IsAgree = model.IsAgree
                        };
                        var Result = await _userManager.CreateAsync(user, model.Password);
                        if (Result.Succeeded)
                        {
                            return RedirectToAction(nameof(SignIn));
                        }
                        foreach (var error in Result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                    ModelState.AddModelError(string.Empty, "Email is already Exist");
                    return View(model);
                }
                ModelState.AddModelError(string.Empty, "UserName is already Exist");
            }
            return View(model);
        }
        #endregion
        #region SignIn
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(SignInViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user is not null)
                {
                    var Flag = await _userManager.CheckPasswordAsync(user,model.Password);
                    if (Flag) {
                        var Result = await _signInManager.PasswordSignInAsync(user,model.Password,model.RememberMe,false);
                        if (Result.Succeeded)
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid Login");
            }
            return View(model);
        }
        #endregion
        #region SignOut
        public new async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }
        #endregion
        #region AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
        #endregion
    }
}
