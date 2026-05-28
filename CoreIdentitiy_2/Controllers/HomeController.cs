using System.Diagnostics;
using CoreIdentitiy_2.Models;
using CoreIdentitiy_2.Models.AppUsers.RequestModels;
using CoreIdentitiy_2.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult; //Namespace de özel bir tip tanýmlama

namespace CoreIdentitiy_2.Controllers
{
    [AutoValidateAntiforgeryToken]//Get ile sayfada verilen özel bir token sayesinde postun tokensýz yapýlamamasýný saðlar
    public class HomeController : Controller
    {


        private readonly ILogger<HomeController> _logger;

        //Identity kütüphanesi crud ve servis iþlemleri için bir takým sýnýflara sahiptir.

        //Bu manager classlarýn sizin  ilgili ýdentity yapýlarýnýzýn 

        readonly UserManager<AppUser> _userManager; //Kullanýcý ekleme,kullanýcý silme , kullanýcý güncelleme 

        //readonly yapýlýyorsa property nin set kaldýrýp ona constructor haricinde deðer atayamayýz

        //public int MyProperty { get; }

        readonly RoleManager<AppRole> _roleManager; //Rol sistemi için 

        readonly SignInManager<AppUser> _signInManager;//giriþ iþlemleri için

        public HomeController(ILogger<HomeController> logger,UserManager<AppUser> userManager,RoleManager<AppRole> roleManager,SignInManager<AppUser> signInManager)
        {
            _logger = logger;

            _userManager = userManager;


            _roleManager = roleManager;

            _signInManager = signInManager;

          //  MyProperty = 12;
        }

        public IActionResult Index()
        {

          //  MyProperty = 12;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        public IActionResult Register() {



            return View();
        
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserRegisterRequestModel model)
        {

            if (ModelState.IsValid == true)
            {


                AppUser appUser = new()
                { 

                    UserName = model.UserName,
                    Email = model.Email
                };

                IdentityResult result = await _userManager.CreateAsync(appUser, model.Password);

                if (result.Succeeded) {




                    //Admin eklemek için tek kullanýmlýk kodlar

                    //AppRole appRole = await _roleManager.FindByNameAsync("Admin");//Admin ismindeki rolü bulabilrise Role nesnesini appRole atacak bulamazsa appRole null olacak
                    ////Eðer o rol yoksa admin o role atadýk
                    //if (appRole == null) await _roleManager .CreateAsync(new AppRole() { Name = "Admin" });//Admin isminde rol yarattýk
                    // Kullanýcýyý Admin rolüne ekleyelim
                    //await _userManager.AddToRoleAsync(appUser,"Admin");//appUser deðiþkeninin tuttuðu kullanýcý nesnesini Admin isimli rrole ekledik


                    //Member  eklemek için tek kullanýmlýk kodlar
                    // AppRole appRole = await _roleManager.FindByNameAsync("Member");
                    //Member ismindeki rolü bulabilrise Role nesnesini appRole atacak
                    //bulamazsa appRole null olacak

                    ////Eðer o rol yoksa admin o role atadýk
                    //   if (appRole == null) await _roleManager .CreateAsync(new AppRole() { Name = "Member" });
                    //Admin isminde rol yarattýk
                    //// Kullanýcýyý Admin rolüne ekleyelim
                    ///

                    await _userManager.AddToRoleAsync(appUser,"Member");//appUser deðiþkeninin tuttuðu kullanýcý nesnesini Admin isimli rrole ekledik


                    return RedirectToAction("Index");

                }

                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);

        }
        //Unutmayýn ki IdentityUser nesnesine ulaþabilmek için Authorize attribute olmasý gereklidir

        [Authorize(Roles="Admin")]
        public IActionResult AdminPanel() {


            return View();
        
        }
        [Authorize(Roles = "Member")]
        public IActionResult MemberPanel() {


            return View();
        }

        public IActionResult SignIn(string returnUrl) {

            UserSignInRequestModel usModel = new()
            {

                ReturnUrl = returnUrl
            };

            return View(usModel);
        }

        [HttpPost]

        public async Task<IActionResult> SignIn(UserSignInRequestModel model) {

            if(ModelState.IsValid)//Model geçerliyse
            {

                AppUser appUser = await _userManager.FindByNameAsync(model.UserName); //await ile bir taskin direk sonucunu beklediðiniz içinonu elde ederiz
                if (appUser == null)
                {
                    ModelState.AddModelError("", "Kullanýcý bulunamadý.");
                    return View(model);
                }
                //Kullancýyý ismine göre bul
                SignInResult result = await _signInManager.PasswordSignInAsync(appUser, model.Password, model.RememberMe,true);

                if (result.Succeeded)
                {
                    if (!string.IsNullOrWhiteSpace(model.ReturnUrl))//istediði sayfaya gidemediyse returnurl varsa
                    {
                        return Redirect(model.ReturnUrl);         
                    }
                    IList<string> roles = await _userManager.GetRolesAsync(appUser);
                    if (roles.Contains("Admin")) {

                        return RedirectToAction("AdminPanel");
                    }
                    else if(roles.Contains("Member"))
                    {
                        return RedirectToAction("MemberPanel");
                    }
                    return RedirectToAction("Panel");
                }
                else if (result.IsLockedOut)
                {
                    DateTimeOffset? lockOutEndDate = (await _userManager.GetLockoutEndDateAsync(appUser));

                    ModelState.AddModelError("", $"Hesabýnýz {(lockOutEndDate.Value.UtcDateTime - DateTime.UtcNow).Minutes} " +
                        $"dakika süreyle askýya alýnmýþtýr.");
                }
                else {

                    string message = "";
                    if (appUser != null)
                    {
                        int maxFailedAttempts = _userManager.Options.Lockout.MaxFailedAccessAttempts; //þuana kadar yanlýþ giriþ
                        message = $"Eðer {maxFailedAttempts - await _userManager.GetAccessFailedCountAsync(appUser)}kez daha yanlýþ" +
                            $"giriþ yaparsanýz hesabýnýz geçici olarak askýya alýnacaktýr";
                    }
                    else {

                        message = "Kullanýcý bulunamadý";
                    }
                    ModelState.AddModelError("",message);
                }      
            }
            return View(model);
        
        }

        public IActionResult Panel() {

            return View();
        
        }

        public IActionResult AccessDenied()
        {

            return View();

        }

        public async Task<IActionResult> SignOut() {

            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }
    }
}
