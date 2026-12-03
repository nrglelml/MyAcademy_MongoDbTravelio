using System.Globalization;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Travel.Web.DTOs.ReportDtos;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.Entities;
using Travel.Web.Helpers;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.ReportServices
{
    public class ReportService(IReservationService _reservations, ITourService _tours) : IReportService
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        public async Task<ReportData?> GetAsync(string tourId, string? tourDateId, bool includeCancelled)
        {
            var tour = await _tours.GetByIdAsync(tourId);
            if (tour == null) return null;

            var list = await _reservations.GetAllAsync(new ReservationFilter { TourId = tourId });
            if (!string.IsNullOrEmpty(tourDateId)) list = list.Where(r => r.TourDateId == tourDateId).ToList();
            if (!includeCancelled) list = list.Where(r => r.Status != ReservationStatus.Cancelled).ToList();

            var title = tour.Title.GetLocalized("tr");
            var selected = string.IsNullOrEmpty(tourDateId) ? null : tour.TourDates.FirstOrDefault(d => d.Id == tourDateId);

            return new ReportData
            {
                TourTitle = title,
                DateLabel = selected != null ? selected.StartDate.ToString("d MMMM yyyy", Tr) : "Tüm tarihler",
                IncludeCancelled = includeCancelled,
                Rows = list
                    .Select(r => new ReportRow
                    {
                        FullName = r.CustomerFullName,
                        Email = r.CustomerEmail,
                        Phone = r.CustomerPhone,
                        TourTitle = title,
                        TourDate = tour.TourDates.FirstOrDefault(d => d.Id == r.TourDateId)?.StartDate ?? r.TourStartDate,
                        Adults = r.AdultCount,
                        Children = r.ChildCount,
                        ReservationDate = r.ReservationDate.ToLocalTime(),
                        TotalPrice = r.TotalPrice,
                        Status = StatusText(r.Status),
                        IsCancelled = r.Status == ReservationStatus.Cancelled
                    })
                    .OrderBy(r => r.TourDate).ThenBy(r => r.ReservationDate)
                    .ToList()
            };
        }

        // ------------------------------ EXCEL ------------------------------
        public MemoryStream BuildExcel(ReportData d)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Katılımcılar");

            ws.Cell("A1").Value = "Tur Katılımcı Raporu";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 16;
            ws.Cell("A2").Value = "Tur: " + d.TourTitle;
            ws.Cell("A3").Value = "Tur tarihi: " + d.DateLabel + (d.IncludeCancelled ? "" : "  ·  İptal edilenler dahil değil");
            ws.Cell("A4").Value = "Oluşturulma: " + d.GeneratedAt.ToString("dd.MM.yyyy HH:mm");
            ws.Range("A2:A4").Style.Font.FontColor = XLColor.FromHtml("#6A7C88");

            string[] headers = { "Ad Soyad", "E-posta", "Telefon", "Tur", "Tur Tarihi", "Yetişkin", "Çocuk",
                                 "Toplam Kişi", "Rezervasyon Tarihi", "Toplam Ücret", "Durum" };
            const int headerRow = 6;
            for (var c = 0; c < headers.Length; c++)
            {
                var cell = ws.Cell(headerRow, c + 1);
                cell.Value = headers[c];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0E2A3B");
            }

            var row = headerRow + 1;
            foreach (var r in d.Rows)
            {
                ws.Cell(row, 1).Value = r.FullName;
                ws.Cell(row, 2).Value = r.Email;
                ws.Cell(row, 3).Value = r.Phone;
                ws.Cell(row, 4).Value = r.TourTitle;
                ws.Cell(row, 5).Value = r.TourDate.Date;
                ws.Cell(row, 6).Value = r.Adults;
                ws.Cell(row, 7).Value = r.Children;
                ws.Cell(row, 8).Value = r.Persons;
                ws.Cell(row, 9).Value = r.ReservationDate;
                ws.Cell(row, 10).Value = (double)r.TotalPrice;
                ws.Cell(row, 11).Value = r.Status;

                ws.Cell(row, 5).Style.DateFormat.Format = "dd.MM.yyyy";
                ws.Cell(row, 9).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";
                ws.Cell(row, 10).Style.NumberFormat.Format = "#,##0.00 \"TL\"";
                if (r.IsCancelled) ws.Range(row, 1, row, 11).Style.Font.FontColor = XLColor.FromHtml("#B45A4F");
                row++;
            }

            var last = row - 1;

            // Toplam satırı (iptaller hariç)
            ws.Cell(row, 1).Value = "Toplam (iptal edilenler hariç)";
            ws.Cell(row, 8).Value = d.TotalPersons;
            ws.Cell(row, 10).Value = (double)d.TotalRevenue;
            ws.Cell(row, 10).Style.NumberFormat.Format = "#,##0.00 \"TL\"";
            ws.Range(row, 1, row, 11).Style.Font.Bold = true;
            ws.Range(row, 1, row, 11).Style.Fill.BackgroundColor = XLColor.FromHtml("#F7F5F0");

            ws.Range(headerRow, 1, last, 11).SetAutoFilter();
            ws.SheetView.FreezeRows(headerRow);
            ws.Columns(1, 11).AdjustToContents(headerRow, row);
            var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;
            return ms;
        }

        // ------------------------------- PDF -------------------------------
        public MemoryStream BuildPdf(ReportData d)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(24);
                    page.DefaultTextStyle(x => x.FontSize(8));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Tur Katılımcı Raporu").FontSize(16).Bold().FontColor("#0e2a3b");
                        col.Item().Text("Tur: " + d.TourTitle).FontSize(10);
                        col.Item().Text($"Tur tarihi: {d.DateLabel}" + (d.IncludeCancelled ? "" : "  ·  İptal edilenler dahil değil") +
                                        $"   ·   Oluşturulma: {d.GeneratedAt:dd.MM.yyyy HH:mm}")
                           .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(6).LineHorizontal(1).LineColor("#0fa3a3");
                    });

                    page.Content().PaddingVertical(8).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(2.0f);  // Ad Soyad
                            c.RelativeColumn(2.6f);  // E-posta
                            c.RelativeColumn(1.7f);  // Telefon
                            c.RelativeColumn(2.4f);  // Tur
                            c.RelativeColumn(1.3f);  // Tur Tarihi
                            c.RelativeColumn(0.9f);  // Yetişkin
                            c.RelativeColumn(0.8f);  // Çocuk
                            c.RelativeColumn(0.9f);  // Toplam Kişi
                            c.RelativeColumn(1.6f);  // Rezervasyon Tarihi
                            c.RelativeColumn(1.4f);  // Toplam Ücret
                            c.RelativeColumn(1.2f);  // Durum
                        });

                        table.Header(h =>
                        {
                            foreach (var t in new[] { "Ad Soyad", "E-posta", "Telefon", "Tur", "Tur Tarihi", "Yetişkin",
                                                      "Çocuk", "Toplam Kişi", "Rezervasyon Tarihi", "Toplam Ücret", "Durum" })
                                h.Cell().Element(Th).Text(t).FontColor(Colors.White).Bold();
                        });

                        foreach (var r in d.Rows)
                        {
                            var color = r.IsCancelled ? "#b45a4f" : "#0e2a3b";
                            table.Cell().Element(Td).Text(r.FullName).FontColor(color);
                            table.Cell().Element(Td).Text(r.Email).FontColor(color);
                            table.Cell().Element(Td).Text(r.Phone).FontColor(color);
                            table.Cell().Element(Td).Text(r.TourTitle).FontColor(color);
                            table.Cell().Element(Td).Text(r.TourDate.ToString("dd.MM.yyyy")).FontColor(color);
                            table.Cell().Element(Td).Text(r.Adults.ToString()).FontColor(color);
                            table.Cell().Element(Td).Text(r.Children.ToString()).FontColor(color);
                            table.Cell().Element(Td).Text(r.Persons.ToString()).FontColor(color);
                            table.Cell().Element(Td).Text(r.ReservationDate.ToString("dd.MM.yyyy HH:mm")).FontColor(color);
                            table.Cell().Element(Td).Text(r.TotalPrice.ToString("N2", Tr) + " TL").FontColor(color);
                            table.Cell().Element(Td).Text(r.Status).FontColor(color);
                        }

                        table.Cell().ColumnSpan(7).Element(Tf).AlignRight().Text("Toplam (iptal edilenler hariç)").Bold();
                        table.Cell().Element(Tf).Text(d.TotalPersons.ToString()).Bold();
                        table.Cell().Element(Tf).Text("");
                        table.Cell().Element(Tf).Text(d.TotalRevenue.ToString("N2", Tr) + " TL").Bold();
                        table.Cell().Element(Tf).Text("");
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Darken1));
                        t.Span("Sayfa "); t.CurrentPageNumber(); t.Span(" / "); t.TotalPages();
                    });
                });
            });

            var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            ms.Position = 0;
            return ms;
        }

        private static IContainer Th(IContainer c) => c.Background("#0e2a3b").Padding(4);
        private static IContainer Td(IContainer c) => c.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);
        private static IContainer Tf(IContainer c) => c.Background("#f7f5f0").Padding(4);

        private static string StatusText(ReservationStatus s) => s switch
        {
            ReservationStatus.Confirmed => "Onaylandı",
            ReservationStatus.Cancelled => "İptal Edildi",
            _ => "Bekliyor"
        };
    }
}