namespace Travel.Web.Services.ImageServices
{
  

        public class ImageService(IWebHostEnvironment env) : IImageService
        {
            public async Task<string> SaveAsync(IFormFile file, string folder)
            {
                if (!await LooksLikeImage(file))
                    throw new InvalidOperationException("Yüklenen dosya geçerli bir görsel değil.");

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                var dir = Path.Combine(env.WebRootPath, "uploads", folder);
                Directory.CreateDirectory(dir);

                var name = $"{Guid.NewGuid():N}{ext}";
                await using var fs = new FileStream(Path.Combine(dir, name), FileMode.Create);
                await file.CopyToAsync(fs);

                return $"/uploads/{folder}/{name}";
            }

            // Uzantıya güvenme, dosyanın ilk baytlarına bak
            private static async Task<bool> LooksLikeImage(IFormFile file)
            {
                var h = new byte[12];
                await using var s = file.OpenReadStream();
                var read = await s.ReadAsync(h.AsMemory(0, 12));
                if (read < 12) return false;

                var jpg = h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF;
                var png = h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47;
                var webp = h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F' &&
                           h[8] == 'W' && h[9] == 'E' && h[10] == 'B' && h[11] == 'P';
                return jpg || png || webp;
            }
        }
}
