using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Implementation;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels;
using GymManagmentMVC02.ViewModels.Trainer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentMVC02.Controllers
{
    public class MemberController : Controller
    {
        readonly IMemberRepo _memberRepo;
        readonly IMemberService _memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberRepo memberRepo, IMemberService memberService,IAttachmentService attachmentService)
        {
            _memberRepo = memberRepo;
            _memberService = memberService;
            this.attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllPlansAsync();
            return View(members);
        }
        public async Task<IActionResult> Details(int id)
        {
            var member = await _memberService.GetMemberDetailsAsync(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)  return View(newMember);
           
              var result = await _memberService.AddAsync(newMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists.");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member created successfully.";

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var memberUP = await _memberService.GetMemberForUpdateAsync(id, ct);
            if (memberUP is null) 
            { 
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberUP);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedMember);
            }

            var result = await _memberService.UpdateMemberAsync(id,updatedMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists.");
                return View(updatedMember);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Member not found or cannot be deleted.";
                return RedirectToAction("Index");
            }
            else 
            { 
            TempData["SuccessMessage"] = "Member deleted successfully.";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            //Db
            var photo = await _memberService.GetmemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            //Application
            var fileInapp = attachmentService.GetFile(photo, "MembersPhoto");
            if (fileInapp is null) return NotFound();
            return File(fileInapp.Value.stream, fileInapp.Value.ContentType);
            //=>view
        }
    }
}
