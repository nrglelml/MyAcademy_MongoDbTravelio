using AutoMapper;
using MongoDB.Driver;
using Travel.Web.DTOs.DestinationDtos;
using Travel.Web.Entities;
using Travel.Web.Settings;

namespace Travel.Web.Services.DestinationServices
{
    public class DestinationService : IDestinationService
    {
        private readonly IMongoCollection<Destination> _destination;
        private readonly IMongoCollection<Tour> _tours;
        private readonly IMapper _mapper;

        public DestinationService(IMongoDatabase database,IDatabaseSettings databaseSettings,IMapper mapper)
        {
            _destination = database.GetCollection<Destination>(databaseSettings.DestinationCollectionName);
            _tours = database.GetCollection<Tour>(databaseSettings.TourCollectionName);
            _mapper = mapper;
        }
        public async Task CreateAsync(CreateDestination dto)
        {
            var destination = _mapper.Map<Destination>(dto);
            await _destination.InsertOneAsync(destination);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var tourUse = await _tours.Find(t => t.DestinationId == id).AnyAsync();
            if (tourUse) return false;

            await _destination.DeleteOneAsync(d => d.Id == id);
            return true;
        }

        public async Task<List<ResultDestination>> GetActiveAsync()
        {
           var list = await _destination.Find(d => d.IsActive).ToListAsync();
            return _mapper.Map<List<ResultDestination>>(list);
        }

        public async Task<List<ResultDestination>> GetAllAsync()
        {
            var list = await _destination.Find(d => true).ToListAsync();
            return _mapper.Map<List<ResultDestination>>(list);
        }

        public Task<ResultDestination?> GetByIdAsync(string id)
        {
           var destination = _destination.Find(d => d.Id == id).FirstOrDefault();
            return Task.FromResult(_mapper.Map<ResultDestination?>(destination));
        }

        public async Task ToggleActiveAsync(string id)
        {
            var dest=_destination.Find(d => d.Id == id).FirstOrDefault();
            if (dest == null) return;

            await _destination.UpdateOneAsync(d => d.Id == id, Builders<Destination>.Update.Set(d => d.IsActive, !dest.IsActive));
        }

        public async Task UpdateAsync(UpdateDestination dto)
        {
            var destination = _mapper.Map < Destination>(dto) ;
            await _destination.ReplaceOneAsync(d => d.Id == dto.Id, destination);
        }
    }
}
