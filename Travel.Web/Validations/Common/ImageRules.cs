namespace Travel.Web.Validations.Common
{
    public static class ImageRules
    {
        public const long MaxBytes = 5 * 1024 * 1024;
        private static readonly string[] Allowed = { ".jpg", ".jpeg", ".png", ".webp" };

        public static bool IsValid(IFormFile? f) =>
            f == null || (f.Length > 0 && f.Length <= MaxBytes &&
                          Allowed.Contains(Path.GetExtension(f.FileName).ToLowerInvariant()));
    }
}
