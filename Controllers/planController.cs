using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.PlanViewModels;

namespace WebApplication2.Controllers
{
    public class planController : Controller
    {
        private readonly IPlanService _planService;

        public planController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var plans = await _planService.GetAllPlansAsync(cancellationToken);
            return View(plans);
        }

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid plan id.";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planService.GetPlanToUpdateAsync(id, cancellationToken);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _planService.UpdatePlanAsync(id, model, cancellationToken);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Plan");
                return View(model);
            }
        }

        #endregion
    }
}
