using Castle.Components.DictionaryAdapter.Xml;
using CoreIdentitiy_2.Models.Admins.AppRoles.PageVMs;
using CoreIdentitiy_2.Models.Admins.AppRoles.ResponseModels;
using CoreIdentitiy_2.Models.Admins.AppUsers.RequestModels;
using CoreIdentitiy_2.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;

namespace CoreIdentitiy_2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        readonly UserManager<AppUser> _userManager;
        readonly RoleManager<AppRole> _roleManager;
        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) {


            _userManager = userManager;
            _roleManager = roleManager;
        }
        public IActionResult Index()
        {
            //List<AppUser> allUsers = _userManager.Users.ToList(); Bütün kullancıları listeler
            //List<AppUser> allUsers = _userManager.Users.Where(x=>x.Email.Contains("@")).ToList();
            //Emaili @ içeren kullanıcıları listeler
            // List<AppUser> nonAdmin = _userManager.Users.Where(x => !x.UserName.Contains("Admin")).ToList();

            //Admin olmayan kullanıcıları listeler

            List<AppUser> nonAdminUser = _userManager.Users.Where(x => !x.UserRoles.Any(x => x.Role.Name == "Admin")).ToList();
            return View(nonAdminUser);
        }

        public IActionResult Create() {

            return View();

        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateUserRequestModel model)
        {
            if (ModelState.IsValid) {
                AppUser appUser = new()
                {
                    UserName = model.UserName, Email = model.Email
                };

                IdentityResult result = await _userManager.CreateAsync(appUser, $"{model.UserName}123");
                //if (result.Succeeded)
                //{

                //    await _userManager.AddToRoleAsync(appUser,"Member");
                //}

                if (result.Succeeded) {
                    if (await _roleManager.FindByNameAsync("Member") == null) await _roleManager.CreateAsync(new() { Name = "Member" });
                    await _userManager.AddToRoleAsync(appUser, "Member");

                }

                foreach (IdentityError error in result.Errors) {

                    ModelState.AddModelError("", error.Description);
                }
            }


            return View(model);

        }

        public async Task<IActionResult> AssignRole(int id) {

            AppUser appUser = await _userManager.Users.SingleOrDefaultAsync(x => x.Id == id);

            IList<string> userRoles = await _userManager.GetRolesAsync(appUser);//Elimize geçen kullanıcının rolleri
            List<AppRole> appRoles = _roleManager.Roles.ToList();//bütün roller

            List<AppRoleResponseModel> roles = new();
            foreach (AppRole role in appRoles)
            {
                roles.Add(new()

                {
                    RoleID = role.Id,
                    RoleName= role.Name,
                    Checked  = userRoles.Contains(role.Name)
                }
                    );
            }

            AssignRolePageVM arVM = new()
            {

                UserID = id,
                Roles = roles
            };
            return View(arVM);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole(AssignRolePageVM model ) {


            AppUser appUser = await _userManager.Users.SingleOrDefaultAsync(x=>x.Id == model.UserID);

            IList<string> userRoles = await _userManager.GetRolesAsync(appUser);

            foreach (AppRoleResponseModel role in model.Roles)
            {
                if (role.Checked && !userRoles.Contains(role.RoleName))
                {

                    await _userManager.AddToRoleAsync(appUser, role.RoleName);
                }
                else if (!role.Checked && userRoles.Contains(role.RoleName))
                {
                    await _userManager.RemoveFromRoleAsync(appUser,role.RoleName);
                }
            }

            return RedirectToAction("Index");
        }
    }
}
