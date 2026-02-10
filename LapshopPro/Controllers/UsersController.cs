using LapshopPro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LapshopPro.Controllers
{
    public class UsersController : Controller
    {
        //private readonly ILogger<UsersController> _logger;
        private UserManager<ApplicationUsers> _UserManager;
        private SignInManager<ApplicationUsers> _SignInManager;

        public UsersController(UserManager<ApplicationUsers> LoggerUser,
             SignInManager<ApplicationUsers> SignInManager)
        {
            _UserManager = LoggerUser;
            _SignInManager = SignInManager;
            //_logger = LoggerFactory.Create(builder => 
            //{
            //    builder.AddConsole();
            //}).CreateLogger<UsersController>();     
        }
        public IActionResult Login(string returnUrl)
        {
            //ViewData["ReturnUrl"] = returnUrl;
            UsersModel userModel = new UsersModel()
            {
                ReturnURL = returnUrl
            };
            return View(userModel);
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UsersModel userModel /*, string? returnUrl*/)
        {
            var result = await _SignInManager.PasswordSignInAsync(
                userModel.Email,          // username (طالما انت مخليه = email)
                userModel.Password,
                isPersistent: false,       // Remember me
                lockoutOnFailure: true     // أفضل للأمان
            );
            var user = await _UserManager.FindByEmailAsync(userModel.Email);        

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(userModel.ReturnURL) && Url.IsLocalUrl(userModel.ReturnURL))
                    return Redirect(userModel.ReturnURL);

                return RedirectToAction("Index", "Home");
            }


            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Account is locked. Try again later.");
                return View(userModel);
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(userModel);
        }

        public IActionResult Register()
        {
            return View(new UsersModel());
        }
        [HttpPost]
        public async Task<IActionResult> Register(UsersModel UserModel)
        {
            if (!ModelState.IsValid)
                return View("Register", UserModel);

            ApplicationUsers NewUser = new ApplicationUsers()
            {
                UserName = UserModel.Email,
                Email = UserModel.Email,
                FirstName = UserModel.FirstName,
                LastName = UserModel.LastName

            };

            var Reuslt = await _UserManager.CreateAsync(NewUser, UserModel.Password);

            if (Reuslt.Succeeded)
            {
                await _UserManager.AddToRoleAsync(NewUser, "Customer");

                return RedirectToAction("Login");
                 
            }
            foreach (var error in Reuslt.Errors)
                ModelState.AddModelError("", error.Description);

            return View("Register", UserModel);
        }

        public async Task<IActionResult> Logout()
        {
            await _SignInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

    }
}
