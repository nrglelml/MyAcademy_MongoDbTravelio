using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MongoDB.Driver;
using System.Net.Mail;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;
using Travel.Web.Settings;

namespace Travel.Web.Controllers
{
    public class ContactController(IMongoDatabase _db, IStringLocalizer<SharedResource> L, IDatabaseSettings _s) : Controller
    {
        [HttpGet]
        public IActionResult Index() => View(new ContactForm());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactForm f)
        {
            if (string.IsNullOrWhiteSpace(f.Name)) ModelState.AddModelError(nameof(f.Name), L["Err_Required"]);
            if (string.IsNullOrWhiteSpace(f.Email)) ModelState.AddModelError(nameof(f.Email), L["Err_Required"]);
            else if (!ValidEmail(f.Email)) ModelState.AddModelError(nameof(f.Email), L["Err_Email"]);
            if (string.IsNullOrWhiteSpace(f.Subject)) ModelState.AddModelError(nameof(f.Subject), L["Err_Required"]);
            if (string.IsNullOrWhiteSpace(f.Message)) ModelState.AddModelError(nameof(f.Message), L["Err_Required"]);
            else if (f.Message.Trim().Length < 10) ModelState.AddModelError(nameof(f.Message), L["Err_MessageShort"]);

            if (!ModelState.IsValid) return View(f);

            await _db.GetCollection<ContactMessages>(_s.ContactMessagesCollectionName).InsertOneAsync(new ContactMessages
            {
                Name = f.Name!.Trim(),
                Email = f.Email!.Trim(),
                Subject = f.Subject!.Trim(),
                Message = f.Message!.Trim()
            });

            TempData["ContactSuccess"] = L["Contact_Success"].Value;
            return RedirectToAction(nameof(Index));
        }

        static bool ValidEmail(string e)
        {
            try { return new MailAddress(e).Address == e.Trim(); } catch { return false; }
        }
    }
}
