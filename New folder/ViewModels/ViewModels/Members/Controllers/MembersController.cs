using GymManagement.Entities;
using GymManagement.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class MembersController : Controller
    {
        private static readonly List<Member> _members = new();
        private static int _nextId = 1;

        public IActionResult Index()
        {
            var memberViewModels = _members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            }).ToList();

            return View(memberViewModels);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateMemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var member = new Member
            {
                Id = _nextId++,
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                BuildingNumber = model.BuildingNumber,
                Street = model.Street,
                City = model.City
            };

            _members.Add(member);
            return RedirectToAction(nameof(Index));
        }
    }
}