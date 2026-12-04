using System.Globalization;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.DestinationServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.UiServices
{
    public interface IDestinationListService { Task<List<DestinationCardVm>> GetAsync(); }

    public class DestinationListService(IDestinationService _destinations, ITourService _tours) : IDestinationListService
    {
        static string Pick(IDictionary<string, string>? d)
        {
            if (d == null || d.Count == 0) return "";
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            foreach (var k in new[] { lang, "tr", "en" })
                if (d.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return d.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
        }

        public async Task<List<DestinationCardVm>> GetAsync()
        {
            var dests = (await _destinations.GetAllAsync()).Where(d => d.IsActive).ToList();
            var tours = await _tours.GetAllAsync(new TourFilterDto { IsActive = true });
            var counts = tours.Where(t => t.DestinationId != null)
                              .GroupBy(t => t.DestinationId!)
                              .ToDictionary(g => g.Key, g => g.Count());

            return dests.Select(d => new DestinationCardVm
            {
                Id = d.Id,
                Name = Pick(d.Name),
                ImageUrl = d.ImageUrl,
                TourCount = counts.GetValueOrDefault(d.Id)
            }).OrderByDescending(x => x.TourCount).ToList();
        }
    }
}
