using Dreams.HR.DAL.Model;
using Dreams.HR.PL.Models.Role;
using Dreams.HR.PL.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dreams.HR.PL.Controllers
{
    [Authorize(Roles ="Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleController(RoleManager<IdentityRole> roleManager,UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }
        #region AllRoles
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var roles = Enumerable.Empty<RoleViewModel>();
            roles = await _roleManager.Roles.Select(R => new RoleViewModel()
            {
                Id = R.Id,
                RoleName = R.Name
            }).ToListAsync();
            return View(roles);
        }
        #endregion
        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return  View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var Result = await _roleManager.CreateAsync(new IdentityRole(){Name = model.RoleName});
                if (Result.Succeeded)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Invalid Role Name");
            }
            return View(model);
        }
        #endregion
        #region GetRole
        [HttpGet]
        public async Task<IActionResult> Details(string? id, string viewName = "Details")
        {
            if (id is null) return BadRequest();
            var model = await _roleManager.FindByIdAsync(id);
            if (model is null) return NotFound();
            var Role = new RoleViewModel()
            {
                Id = model.Id,
                RoleName = model.Name,
            };
            return View(viewName, Role);
        }
        #endregion
        #region UpdateUser
        [HttpGet]
        public async Task<IActionResult> Update(string? id)
        {
            return await Details(id, "Update");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromRoute] string? id, RoleViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                var roleFromDb = await _roleManager.FindByIdAsync(id);
                if (roleFromDb is null) return NotFound();
                var exist = await _roleManager.FindByNameAsync(model.RoleName);
                if (exist is null || exist.Id == roleFromDb.Id)
                {
                    roleFromDb.Name = model.RoleName;
                    var Result = await _roleManager.UpdateAsync(roleFromDb);
                    if (Result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid Role Name");
            }
            return View(model);
        }
        #endregion
        #region DeleteUser
        [HttpGet]
        public async Task<IActionResult> Delete(string? id)
        {
            return await Details(id, "Delete");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] string? id, RoleViewModel model)
        {
            try
            {
                if (id != model.Id) return BadRequest();
                var roleFromDb = await _roleManager.FindByIdAsync(id);
                if (roleFromDb is null) return NotFound();
                var Result = await _roleManager.DeleteAsync(roleFromDb);
                if (Result.Succeeded)
                    return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return View(model);
        }
        #endregion
        #region Add Or Remove User
        [HttpGet]
        public async Task<IActionResult> AddOrRemoveUser(string? roleId)
        {
            if (roleId is null) return BadRequest();
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null) return NotFound();
            var users=await _userManager.Users.ToListAsync();
            var usersinRole = new List<UserInRoleViewModel>();
            foreach (var user in users) {
                var userinRole=new UserInRoleViewModel(){
                        Id = user.Id,
                        UserName=user.UserName,
                        Email=user.Email,
                        IsSelected = await _userManager.IsInRoleAsync(user, role.Name)
                };
                usersinRole.Add(userinRole);   
            }
            ViewData["RoleName"] = role.Name;
            ViewData["RoleId"] = role.Id;
            return View(usersinRole);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrRemoveUser(string? roleId,List<UserInRoleViewModel> model)
        {
            if (roleId is null) return BadRequest();
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null) return NotFound();
            if (ModelState.IsValid) {
                foreach (var user in model)
                {
                    var appUser = await _userManager.FindByIdAsync(user.Id);
                    if (appUser is not null)
                    {
                        if (user.IsSelected && !await _userManager.IsInRoleAsync(appUser, role.Name))
                        {
                            await _userManager.AddToRoleAsync(appUser, role.Name);
                        }
                        else if (!user.IsSelected && await _userManager.IsInRoleAsync(appUser, role.Name))
                        {
                            await _userManager.RemoveFromRoleAsync(appUser, role.Name);
                        }
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        #endregion
    }
}
