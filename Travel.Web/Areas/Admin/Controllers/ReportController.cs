using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.RegularExpressions;
using Travel.Web.Services.ReportServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class ReportController(IReportService _service) : BaseAdminController
    {
        [HttpGet]
        public async Task<IActionResult> Participants(string tourId, string? tourDateId, string format = "excel", bool includeCancelled = true)
        {
            var data = await _service.GetAsync(tourId, tourDateId, includeCancelled);
            if (data == null) return NotFound();

            if (data.Rows.Count == 0)
            {
                TempData["Error"] = "Seçilen kriterlere uygun rezervasyon bulunamadı, rapor oluşturulmadı.";
                return RedirectToAction("Index", "Tour");
            }

            var name = $"Katilimci-Raporu_{Slug(data.TourTitle)}_{DateTime.Now:yyyyMMdd-HHmm}";

            // Dosya diske yazılmaz, MemoryStream doğrudan indirilir
            return format.Equals("pdf", StringComparison.OrdinalIgnoreCase)
                ? File(_service.BuildPdf(data), "application/pdf", name + ".pdf")
                : File(_service.BuildExcel(data),
                       "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name + ".xlsx");
        }

        private static string Slug(string s)
        {
            var map = new Dictionary<char, string>
            {
                ['ç'] = "c",
                ['ğ'] = "g",
                ['ı'] = "i",
                ['ö'] = "o",
                ['ş'] = "s",
                ['ü'] = "u",
                ['Ç'] = "C",
                ['Ğ'] = "G",
                ['İ'] = "I",
                ['Ö'] = "O",
                ['Ş'] = "S",
                ['Ü'] = "U"
            };
            var sb = new StringBuilder();
            foreach (var ch in s)
            {
                if (map.TryGetValue(ch, out var r)) sb.Append(r);
                else if (ch < 128 && char.IsLetterOrDigit(ch)) sb.Append(ch);
                else if (ch == ' ' || ch == '-') sb.Append('-');
            }
            var slug = Regex.Replace(sb.ToString(), "-+", "-").Trim('-');
            return slug.Length > 40 ? slug[..40] : slug;
        }
    }
}
