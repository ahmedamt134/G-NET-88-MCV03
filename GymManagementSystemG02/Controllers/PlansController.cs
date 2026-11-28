using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanRepository _planRepository;

        public IMembershipRepository _membershipRepository { get; }

        public PlansController([FromKeyedServices("Repo")]IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();
            //ViewData["Hamade"] = "Hamada at Route:)";
            //ViewBag.Age = 30;
            return View(plans);

        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var plan = await _planRepository.GetplanByIdAsync(id);
            if (plan is null || plan.IsActive) 
            {
                TempData["ErrorMassage"] = "This plan can't be Edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembershipsAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembershipsAsync) 
            {
                TempData["ErrorMassage"] = "This plan has memberships.";
                return RedirectToAction(nameof(Index));

            }

            return View(plan);
            
        }


        public async Task<IActionResult> Edit([FromRoute]int id,Plan UpdatePlan ,CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(UpdatePlan);

            var plan = await _planRepository.GetplanByIdAsync(id);

            if (plan is null || plan.IsActive)
            {
                TempData["ErrorMassage"] = "This plan can't be Edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembershipsAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembershipsAsync)
            {
                TempData["ErrorMassage"] = "This plan has memberships.";
                return RedirectToAction(nameof(Index));

            }

            plan.DurationDays = UpdatePlan.DurationDays;
            plan.Price = UpdatePlan.Price;
            plan.Description = UpdatePlan.Description;

            var result = await _planRepository.UpdateAsync(ct);

            if(result is null) 
            {
            
                TempData["ErrorMessage"] = "plan failed to update";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "plan update Successfully.";
            return RedirectToAction(nameof(Index));


            return RedirectToAction(nameof(Index));
        }


    }
}
