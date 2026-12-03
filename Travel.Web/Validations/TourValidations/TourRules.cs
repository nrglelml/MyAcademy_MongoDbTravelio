using FluentValidation;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Validations.Common;

namespace Travel.Web.Validations.TourValidations
{
    public abstract class TourRules<T>:AbstractValidator<T> where T:CreateTour
    {
        protected TourRules()
        {
            RuleFor(x => x.Title)
                .RequiredTurkish("Türkçe tur başlığı zorunludur.")
                .MaxLengthEach(150, "Tur başlığı en fazla 150 karakter olabilir.");

            RuleFor(x => x.Description)
                .RequiredTurkish("Türkçe tur açıklaması zorunludur.")
                .MaxLengthEach(4000, "Açıklama en fazla 4000 karakter olabilir.");

            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
            RuleFor(x => x.Country).NotEmpty().WithMessage("Ülke zorunludur.");
            RuleFor(x => x.City).NotEmpty().WithMessage("Şehir zorunludur.");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Kategori seçmelisin.");
            RuleFor(x => x.DestinationId).NotEmpty().WithMessage("Destinasyon seçmelisin.");
            RuleFor(x => x.DurationDays).InclusiveBetween(1, 365).WithMessage("Süre 1 ile 365 gün arasında olmalıdır.");
            RuleFor(x => x.CoverImageUrl).NotEmpty().When(x => x.CoverFile == null)
      .WithMessage("Kapak görseli zorunludur.");

            RuleFor(x => x.CoverFile).Must(f => ImageRules.IsValid(f))
                .WithMessage("Kapak görseli JPG, PNG veya WEBP olmalı ve en fazla 5 MB olmalıdır.");

            RuleForEach(x => x.GalleryFiles).Must(f => ImageRules.IsValid(f))
                .WithMessage("Galeri görselleri JPG, PNG veya WEBP olmalı ve en fazla 5 MB olmalıdır.");

            RuleFor(x => x).Must(x => x.GalleryImages.Count(g => !string.IsNullOrWhiteSpace(g)) + x.GalleryFiles.Count <= 8)
                .WithMessage("Galeriye en fazla 8 görsel ekleyebilirsin.");

            RuleFor(x => x.TourDates).NotEmpty().WithMessage("En az bir tur tarihi eklemelisin.");
            RuleForEach(x => x.TourDates).SetValidator(new TourDateValidator());
            RuleForEach(x => x.DayPrograms).SetValidator(new DayProgramValidator());
        }
    }
}
