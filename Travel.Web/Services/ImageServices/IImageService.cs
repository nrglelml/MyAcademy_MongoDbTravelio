namespace Travel.Web.Services.ImageServices
{
    public interface IImageService
    {
        Task<string> SaveAsync(IFormFile file, string folder);
    }
}
