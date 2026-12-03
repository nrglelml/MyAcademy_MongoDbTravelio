using AutoMapper;
using MongoDB.Driver;
using Travel.Web.DTOs.CategoryDtos;
using Travel.Web.Entities;
using Travel.Web.Settings;

namespace Travel.Web.Services.CategoryServices
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _category;
        private readonly IMongoCollection<Tour> _tours;
        private readonly IMapper _mapper;

   
        public CategoryService(IMongoDatabase database, IDatabaseSettings databaseSettings, IMapper mapper)
        {
            _category = database.GetCollection<Category>(databaseSettings.CategoryCollectionName);
            _tours = database.GetCollection<Tour>(databaseSettings.TourCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAsync(CreateCategory dto)
        {
          var category = _mapper.Map<Category>(dto);
            await _category.InsertOneAsync(category);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var use= await _tours.Find(t => t.CategoryId == id).AnyAsync(); //kategoriye bağlı tur varsa silme
            if(use) return false;

            await _category.DeleteOneAsync(c => c.Id == id);
            return true;
        }

        public async Task<List<ResultCategory>> GetActiveAsync()
        {
            var list= await _category.Find(c => c.IsActive).ToListAsync();
            return _mapper.Map<List<ResultCategory>>(list);
        }

        public async Task<List<ResultCategory>> GetAllAsync()
        {
            var list= await _category.Find(c => true).ToListAsync();
            return _mapper.Map<List<ResultCategory>>(list);
        }

        public Task<ResultCategory?> GetByIdAsync(string id)
        {
           var category= _category.Find(c=>c.Id==id).FirstOrDefault();
            return Task.FromResult(_mapper.Map<ResultCategory?>(category));
        }

        public async Task ToggleActiveAsync(string id)
        {
            var category = _category.Find(c => c.Id == id).FirstOrDefault();
            if (category == null) return;
            await _category.UpdateOneAsync(
                c => c.Id == id,
                Builders<Category>.Update.Set(c => c.IsActive, !category.IsActive)
            );
        }

        public async Task UpdateAsync(UpdateCategory dto)
        {
            var category=_mapper.Map<Category>(dto);
            await _category.ReplaceOneAsync(c=>c.Id==category.Id,category);
        }
    }
}
