using AutoMapper;
using Dreams.HR.BLL.Interfaces;
using Dreams.HR.DAL.Model;
using Dreams.HR.PL.Helper;
using Dreams.HR.PL.Models.Employee;
using Dreams.HR.PL.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dreams.HR.PL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public EmployeeController(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        #region GetAllEmployees
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _unitOfWork.employeeRepository.GetAllAsync();
            var Result = _mapper.Map<IEnumerable<EmployeeViewModel>>(employees);
            return View(Result);
        }
        #endregion
        #region Search
        public async Task<IActionResult> Search(string inputSearch)
        {
            var employees = string.IsNullOrWhiteSpace(inputSearch)
                ? await _unitOfWork.employeeRepository.GetAllAsync()
                : await _unitOfWork.employeeRepository.GetByNameAsync(inputSearch.Trim());
            var Result = _mapper.Map<IEnumerable<EmployeeViewModel>>(employees);
            return PartialView("PartialViews/EmpTablePartial", Result);
        }
        #endregion
        #region GetEmployee
        [HttpGet]
        public async Task<IActionResult> Details(int? id, string viewName = "Details")
        {
            if (id is null) return BadRequest();
            var model = await _unitOfWork.employeeRepository.GetAsync(id.Value);
            if (model is null) return NotFound();
            if (model.WorkForId is not null)
            {
                var department = await _unitOfWork.departmentRepository.GetAsync(model.WorkForId.Value);
                ViewData["department"] = department;
            }
            var Result = _mapper.Map<EmployeeViewModel>(model);
            return View(viewName, Result);
        }
        #endregion
        #region Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var departments= await _unitOfWork.departmentRepository.GetAllAsync();
            ViewData["departments"] = departments;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                if(model.Image is not null)
                {
                    model.ImageName = DocumentSettings.Upload(model.Image,"images");
                }
                var Emp = _mapper.Map<Employee>(model);
                await _unitOfWork.employeeRepository.AddAsync(Emp);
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
            var departments = await _unitOfWork.departmentRepository.GetAllAsync();
            ViewData["departments"] = departments;
            return await Details(id, "Update");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromRoute] int? id, EmployeeViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                // Keep old image by default
                var ExisImg = model.ImageName;
                // If user uploaded a new image
                if (model.Image != null)
                {
                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(model.ImageName))
                    {
                        DocumentSettings.Delete(model.ImageName, "images");
                    }
                    // Upload new image
                    ExisImg = DocumentSettings.Upload(model.Image, "images");
                }
                model.ImageName = ExisImg;

                var Emp = _mapper.Map<Employee>(model);
                _unitOfWork.employeeRepository.Update(Emp);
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
        public async Task<IActionResult> Delete([FromRoute] int? id, EmployeeViewModel model)
        {
            try
            {
                if (id != model.Id) return BadRequest();
                var Emp = _mapper.Map<Employee>(model);
                _unitOfWork.employeeRepository.Delete(Emp);
                var Result = await _unitOfWork.SaveChangesAsync();
                if (Result > 0)
                {
                    if (model.ImageName is not null)
                    {
                        DocumentSettings.Delete(model.ImageName, "images");
                    }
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
