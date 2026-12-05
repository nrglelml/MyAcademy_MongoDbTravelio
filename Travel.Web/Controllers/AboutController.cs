using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.DestinationServices;
using Travel.Web.Services.TourServices;
using Travel.Web.Settings;

namespace Travel.Web.Controllers
{
   
        public class AboutController(ITourService _tours, IDestinationService _dests, IMongoDatabase _db, IDatabaseSettings _s) : Controller
        {
            public async Task<IActionResult> Index()
            {
                var tours = await _tours.GetAllAsync(new TourFilterDto { IsActive = true });
                var dests = (await _dests.GetAllAsync()).Count(d => d.IsActive);
                var reviews = await _db.GetCollection<BsonDocument>(_s.CommentCollectionName).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);

                return View(new AboutVm { TourCount = tours.Count, DestinationCount = dests, ReviewCount = (int)reviews });
            }
        }



    }

