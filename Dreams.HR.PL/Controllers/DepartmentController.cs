using Dreams.HR.BLL.Interfaces;
using Dreams.HR.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dreams.HR.PL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public DepartmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        #region GetAllDepartments
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var Departments = await _unitOfWork.departmentRepository.GetAllAsync();
            return View(Departments);
        }
        #endregion
        #region GetDepartment
        [HttpGet]
        public async Task<IActionResult> Details(int? id,string viewName="Details")
        {
            if(id is null) return BadRequest();
            var model = await _unitOfWork.departmentRepository.GetAsync(id.Value);
            if (model is null) return NotFound();
            return View(viewName,model);
        }
        #endregion
        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department model)
        {
            if (ModelState.IsValid)
            {
                await _unitOfWork.departmentRepository.AddAsync(model);
                var Result = await _unitOfWork.SaveChangesAsync();
                if (Result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        #endregion
        #region Update
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            return await Details(id,"Update");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromRoute] int? id,Department model)
        {
            if(id!=model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                _unitOfWork.departmentRepository.Update(model);
                var Result = await _unitOfWork.SaveChangesAsync();
                if (Result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        #endregion
        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            return await Details(id, "Delete");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int? id, Department model)
        {
            try
            {
                if (id != model.Id) return BadRequest();
                _unitOfWork.departmentRepository.Delete(model);
                var Result = await _unitOfWork.SaveChangesAsync();
                if (Result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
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
