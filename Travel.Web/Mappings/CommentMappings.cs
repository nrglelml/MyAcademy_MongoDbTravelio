using AutoMapper;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;

namespace Travel.Web.Mappings
{
    public class CommentMappings:Profile
    {
        public CommentMappings()
        {
            CreateMap<Comment , UserCommentVm>().ReverseMap();
        }
    }
}
