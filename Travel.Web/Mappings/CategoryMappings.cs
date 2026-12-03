using AutoMapper;
using Travel.Web.DTOs.CategoryDtos;
using Travel.Web.Entities;

namespace Travel.Web.Mappings
{
    public class CategoryMappings:Profile
    {
        public CategoryMappings()
        {
            CreateMap<CreateCategory, Category>();
            CreateMap<UpdateCategory, Category>();
            CreateMap<Category, ResultCategory>();
            CreateMap<ResultCategory, UpdateCategory>();   // düzenleme formunu doldurmak için
        }
    }
}
