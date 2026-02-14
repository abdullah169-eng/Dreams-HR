using Dreams.HR.DAL.Model;
using Dreams.HR.PL.Helper;
using Dreams.HR.PL.Models.Employee;
using Dreams.HR.PL.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dreams.HR.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        #region AllUsers
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usersFromDb = await _userManager.Users.ToListAsync();
            var users = new List<UserViewModel>();
            foreach (var user in usersFromDb)
            {
                users.Add(new UserViewModel
                {
                    Id = user.Id,
                    UserName=user.UserName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Roles = await _userManager.GetRolesAsync(user)
                });
            }
            return View(users);
        }
        #endregion
        #region Search
        public async Task<IActionResult> Search(string inputSearch)
        {
            IQueryable<ApplicationUser> query = _userManager.Users;
            query = string.IsNullOrWhiteSpace(inputSearch)
                ?  _userManager.Users
                :  _userManager.Users.Where(U => U.Email.ToLower().Contains(inputSearch.ToLower()));
            var usersFromDb = await query.ToListAsync();
            var users = new List<UserViewModel>();
            foreach (var u in usersFromDb)
            {
                users.Add(new UserViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Roles = await _userManager.GetRolesAsync(u)
                });
            }
            return PartialView("PartialViews/UserTablePartial", users);
        }
        #endregion
        #region GetUser
        [HttpGet]
        public async Task<IActionResult> Details(string? id, string viewName = "Details")
        {
            if (id is null) return BadRequest();
            var model = await _userManager.FindByIdAsync(id);
            if (model is null) return NotFound();
            var User = new UserViewModel()
            {
                Id = model.Id,
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Roles = await _userManager.GetRolesAsync(model)
            };
            return View(viewName, User);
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
        public async Task<IActionResult> Update([FromRoute] string? id, UserViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                var userFromDb = await _userManager.FindByIdAsync(id);
                if (userFromDb is null) return NotFound();
                var exist = await _userManager.FindByEmailAsync(model.Email);
                if (exist is not null && exist.Id != userFromDb.Id)
                { ModelState.AddModelError(string.Empty, "Invalid Or Existing Email");
                    return View(model);
                }
                var existUserName = await _userManager.FindByNameAsync(model.UserName);
                if (existUserName is not null && existUserName.Id != userFromDb.Id)
                    { ModelState.AddModelError(string.Empty, "Invalid Or Existing UserName");
                    return View(model);
                }
                userFromDb.UserName = model.UserName;
                userFromDb.Email = model.Email;
                userFromDb.FirstName = model.FirstName;
                userFromDb.LastName = model.LastName;
                var Result = await _userManager.UpdateAsync(userFromDb);
                if (Result.Succeeded)
                {
                     return RedirectToAction(nameof(Index));
                }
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
        public async Task<IActionResult> Delete([FromRoute] string? id, UserViewModel model)
        {
            try
            {
                if (id != model.Id) return BadRequest();
                var userFromDb = await _userManager.FindByIdAsync(id);
                if (userFromDb is null) return NotFound();    
                var Result = await _userManager.DeleteAsync(userFromDb);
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
    }
}
