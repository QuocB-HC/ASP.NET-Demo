using System.Text.Encodings.Web;
using System.Text;
using Demo1.AppData;
using Demo1.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Demo1.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDBContext _context;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IUserStore<AppUser> _userStore;

        public UserController(
            AppDBContext context,
            SignInManager<AppUser> signInManager,
            UserManager<AppUser> userManager,
            IUserStore<AppUser> userStore
            )
        {
            _context = context;
            _signInManager = signInManager;
            _userManager = userManager;
            _userStore = userStore;
        }
        public IActionResult Index()
        {
            return RedirectToAction("Information"); ;
        }
        public async Task<IActionResult> Information()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            if (user == null) return RedirectToAction("Login", "Account");

            var model = new UserInfoViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                Roles = roles.ToList()
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Information(UserInfoViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);

            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Address = model.Address;

            await _userManager.UpdateAsync(user);

            ViewBag.Message = "Thông tin đã được cập nhật.";
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["PwdMsg"] = "Đổi mật khẩu thành công.";
            }
            else
            {
                TempData["PwdError"] = string.Join(", ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction("Information");
        }
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl ?? Url.Content("~/"); // Trang mặc định là Home
            return View();
        }
        [HttpPost]  
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/"); // fallback nếu null

            if (!ModelState.IsValid)
                return View(model);

            AppUser? user = await _userManager.FindByEmailAsync(model.LoginInput)
                            ?? await _userManager.FindByNameAsync(model.LoginInput);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Wrong User Name/Email or Password.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName, model.Password, isPersistent: true, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return LocalRedirect(returnUrl); // dùng LocalRedirect để tránh open redirect attack
            }

            ModelState.AddModelError(string.Empty, "Wrong User Name/Email or Password.");
            return View(model);
        }

        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            // _logger.LogInformation("User logged out.");
            if (returnUrl != null)
            {
                return Redirect(returnUrl);
            }
            else
            {
                // This needs to be a redirect so that the browser performs a new
                // request and the identity for the user gets updated.
                return RedirectToAction("Index", "Home");
            }
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            string returnUrl = Url.Content("~/");

            if (ModelState.IsValid)
            {
                var user = CreateUser(model);
                var emailStore = (IUserEmailStore<AppUser>)_userStore;

                //await _userStore.SetUserNameAsync(user, model.UserName, CancellationToken.None);
                await emailStore.SetEmailAsync(user, model.Email, CancellationToken.None);

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        await _userManager.AddToRoleAsync(user, "Customer");
                        return RedirectToPage("RegisterConfirmation", new { email = model.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _userManager.AddToRoleAsync(user, "Customer");
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return RedirectToAction("Index", "Home");
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                    Console.WriteLine("Error: " + error.Description);
                }
            }

            return View(model);
        }
        private AppUser CreateUser(RegisterViewModel model)
        {
            return new AppUser
            {
                UserName = model.Email,
                Email = model.Email
            };
        }
    }
}
