using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SchoolFeeManagementAPI.Models;
using SchoolFeeManagementAPI.Interfaces.Services;
using Document = QuestPDF.Fluent.Document;

namespace SchoolFeeManagementAPI.Services
{
    public class PdfService : IPdfService
    {
        public async Task<byte[]> GeneratePaymentReceiptAsync(Payment payment)
        {
            return await Task.Run(() =>
            {
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Header()
                            .Text("SCHOOL FEE MANAGEMENT SYSTEM")
                            .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Column(x =>
                            {
                                x.Spacing(20);

                                x.Item().Row(row =>
                                {
                                    row.RelativeItem().Column(col =>
                                    {
                                        col.Item().Text("PAYMENT RECEIPT").Bold().FontSize(16);
                                        col.Item().Text($"Receipt No: RCP{payment.Id:D6}").FontSize(14);
                                        col.Item().Text($"Date: {DateTime.Now:dd/MM/yyyy}").FontSize(14);
                                    });
                                });

                                x.Item().Element(container =>
                                {
                                    container.Border(1).Padding(10).Column(col =>
                                    {
                                        col.Item().Text("PAYMENT DETAILS").Bold().FontSize(14);
                                        col.Item().Row(row =>
                                        {
                                            row.ConstantItem(150).Text("Total Amount:");
                                            row.RelativeItem().Text($"₹{payment.TotalAmount:N2}");
                                        });
                                        col.Item().Row(row =>
                                        {
                                            row.ConstantItem(150).Text("Amount Paid:");
                                            row.RelativeItem().Text($"₹{payment.AmountPaid:N2}");
                                        });
                                        col.Item().Row(row =>
                                        {
                                            row.ConstantItem(150).Text("Payment Method:");
                                            row.RelativeItem().Text(payment.PaymentMethod?.ToString() ?? "N/A");
                                        });
                                        col.Item().Row(row =>
                                        {
                                            row.ConstantItem(150).Text("Payment Date:");
                                            row.RelativeItem().Text(payment.PaidDate?.ToString("dd/MM/yyyy HH:mm") ?? "N/A");
                                        });
                                    });
                                });

                                x.Item().PaddingTop(20).Column(col =>
                                {
                                    col.Item().Text("Thank you for your payment!").FontSize(14).Bold();
                                    col.Item().Text("This is a computer-generated receipt.").FontSize(10).Italic();
                                });
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Generated on ");
                                x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).SemiBold();
                            });
                    });
                });

                return document.GeneratePdf();
            });
        }

        public async Task<byte[]> GeneratePaymentReceiptAsync(PaymentReceiptData receiptData)
        {
            return await Task.Run(() =>
            {
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial));

                        // Header with school branding
                        page.Header().Height(120).Background(Colors.Blue.Lighten3).Padding(20).Column(col =>
                        {
                            col.Item().AlignCenter().Text(receiptData.SchoolName)
                                .FontSize(24).Bold().FontColor(Colors.White);
                            col.Item().AlignCenter().Text(receiptData.SchoolAddress)
                                .FontSize(12).FontColor(Colors.White);
                            col.Item().AlignCenter().Text($"Phone: {receiptData.SchoolPhone} | Email: {receiptData.SchoolEmail}")
                                .FontSize(10).FontColor(Colors.White);
                            if (!string.IsNullOrEmpty(receiptData.SchoolWebsite))
                                col.Item().AlignCenter().Text($"Website: {receiptData.SchoolWebsite}")
                                    .FontSize(10).FontColor(Colors.White);
                        });

                        // Main content
                        page.Content().PaddingVertical(20).Column(x =>
                        {
                            x.Spacing(15);

                            // Receipt title and number
                            x.Item().AlignCenter().Column(col =>
                            {
                                col.Item().Text("PAYMENT RECEIPT").Bold().FontSize(20).FontColor(Colors.Blue.Medium);
                                col.Item().Text($"Receipt No: {receiptData.ReceiptNumber}").FontSize(14).Bold();
                                col.Item().Text($"Payment ID: {receiptData.PaymentId}").FontSize(12);
                            });

                            // Student and payment details in a bordered box
                            x.Item().Border(2).BorderColor(Colors.Blue.Medium).Padding(15).Column(col =>
                            {
                                col.Item().Text("PAYMENT DETAILS").Bold().FontSize(16).FontColor(Colors.Blue.Medium);
                                col.Item().PaddingTop(10).Row(row =>
                                {
                                    row.RelativeItem().Column(leftCol =>
                                    {
                                        leftCol.Item().Text("Student Information").Bold().FontSize(14);
                                        leftCol.Item().PaddingTop(5).Row(r => { r.ConstantItem(80).Text("Name:").Bold(); r.RelativeItem().Text(receiptData.StudentName); });
                                        leftCol.Item().Row(r => { r.ConstantItem(80).Text("Student ID:").Bold(); r.RelativeItem().Text(receiptData.StudentId); });
                                        leftCol.Item().Row(r => { r.ConstantItem(80).Text("Class:").Bold(); r.RelativeItem().Text(receiptData.ClassName); });
                                        leftCol.Item().Row(r => { r.ConstantItem(80).Text("Academic Year:").Bold(); r.RelativeItem().Text(receiptData.AcademicYear); });
                                    });
                                    
                                    row.RelativeItem().Column(rightCol =>
                                    {
                                        rightCol.Item().Text("Payment Information").Bold().FontSize(14);
                                        rightCol.Item().PaddingTop(5).Row(r => { r.ConstantItem(100).Text("Payment Date:").Bold(); r.RelativeItem().Text(receiptData.PaymentDate.ToString("dd/MM/yyyy HH:mm")); });
                                        rightCol.Item().Row(r => { r.ConstantItem(100).Text("Due Date:").Bold(); r.RelativeItem().Text(receiptData.DueDate.ToString("dd/MM/yyyy")); });
                                        rightCol.Item().Row(r => { r.ConstantItem(100).Text("Method:").Bold(); r.RelativeItem().Text(receiptData.PaymentMethod); });
                                        rightCol.Item().Row(r => { r.ConstantItem(100).Text("Fee Type:").Bold(); r.RelativeItem().Text(receiptData.FeeType); });
                                        rightCol.Item().Row(r => { r.ConstantItem(100).Text("Frequency:").Bold(); r.RelativeItem().Text(receiptData.PaymentFrequency); });
                                    });
                                });
                            });
                            
                            // Fee breakdown table
                            x.Item().Border(1).BorderColor(Colors.Grey.Medium).Column(col =>
                            {
                                col.Item().Background(Colors.Blue.Lighten4).Padding(8).Text("FEE BREAKDOWN").Bold().FontSize(14).FontColor(Colors.Blue.Medium);
                                
                                if (receiptData.TuitionFee > 0)
                                    col.Item().Padding(8).Row(r => { r.ConstantItem(200).Text("Tuition Fee:"); r.RelativeItem().AlignRight().Text($"₹{receiptData.TuitionFee:N0}"); });
                                
                                if (receiptData.LibraryFee > 0)
                                    col.Item().Padding(8).Row(r => { r.ConstantItem(200).Text("Library Fee:"); r.RelativeItem().AlignRight().Text($"₹{receiptData.LibraryFee:N0}"); });
                                
                                if (receiptData.BusFee > 0)
                                    col.Item().Padding(8).Row(r => { r.ConstantItem(200).Text("Bus Fee:"); r.RelativeItem().AlignRight().Text($"₹{receiptData.BusFee:N0}"); });
                                
                                if (receiptData.LateFee > 0)
                                    col.Item().Padding(8).Row(r => { r.ConstantItem(200).Text("Late Fee:").FontColor(Colors.Red.Medium); r.RelativeItem().AlignRight().Text($"₹{receiptData.LateFee:N0}").FontColor(Colors.Red.Medium); });
                                
                                col.Item().Border(1).BorderColor(Colors.Blue.Medium).Background(Colors.Blue.Lighten4).Padding(8).Row(r => { r.ConstantItem(200).Text("TOTAL AMOUNT:").Bold().FontSize(14); r.RelativeItem().AlignRight().Text($"₹{receiptData.Amount:N0}").Bold().FontSize(14).FontColor(Colors.Green.Medium); });
                            });
                            
                            // Parent information
                            x.Item().Border(1).BorderColor(Colors.Grey.Medium).Padding(10).Column(col =>
                            {
                                col.Item().Text("PARENT/GUARDIAN INFORMATION").Bold().FontSize(12).FontColor(Colors.Blue.Medium);
                                col.Item().PaddingTop(5).Row(r => { r.ConstantItem(80).Text("Name:").Bold(); r.RelativeItem().Text(receiptData.ParentName); });
                                col.Item().Row(r => { r.ConstantItem(80).Text("Email:").Bold(); r.RelativeItem().Text(receiptData.ParentEmail); });
                                col.Item().Row(r => { r.ConstantItem(80).Text("Phone:").Bold(); r.RelativeItem().Text(receiptData.ParentPhone); });
                            });

                            // Amount highlight box
                            x.Item().AlignCenter().Width(300).Background(Colors.Green.Lighten4).Border(1).BorderColor(Colors.Green.Medium).Padding(15).Column(col =>
                            {
                                col.Item().AlignCenter().Text("TOTAL AMOUNT PAID").Bold().FontSize(12).FontColor(Colors.Green.Medium);
                                col.Item().AlignCenter().Text($"₹{receiptData.Amount:N0}").Bold().FontSize(28).FontColor(Colors.Green.Medium);
                            });

                            // Important notes
                            x.Item().Background(Colors.Grey.Lighten4).Padding(10).Column(col =>
                            {
                                col.Item().Text("Important Notes:").Bold().FontSize(12);
                                col.Item().Text("• This is a computer-generated receipt and does not require signature.").FontSize(10);
                                col.Item().Text("• Please keep this receipt for your records.").FontSize(10);
                                col.Item().Text("• For any queries, contact the school office with this receipt number.").FontSize(10);
                                col.Item().Text("• Payment confirmation has been sent to your registered email and mobile number.").FontSize(10);
                            });

                            // Thank you message
                            x.Item().AlignCenter().PaddingTop(20).Column(col =>
                            {
                                col.Item().Text("Thank you for your payment!").FontSize(16).Bold().FontColor(Colors.Blue.Medium);
                                col.Item().Text("We appreciate your trust in our institution.").FontSize(12).Italic();
                            });
                        });

                        // Footer
                        page.Footer().Height(50).Background(Colors.Blue.Lighten3).Padding(10).Row(row =>
                        {
                            row.RelativeItem().AlignLeft().Text($"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10).FontColor(Colors.White);
                            row.RelativeItem().AlignRight().Text("Powered by School Fee Management System").FontSize(10).FontColor(Colors.White);
                        });
                    });
                });

                return document.GeneratePdf();
            });
        }

        public async Task<string> SaveReceiptAsync(byte[] receiptBytes, string fileName)
        {
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "receipts");
            Directory.CreateDirectory(uploadsPath);
            
            var filePath = Path.Combine(uploadsPath, fileName);
            await File.WriteAllBytesAsync(filePath, receiptBytes);
            
            return filePath;
        }

        public async Task<byte[]> GenerateStudentReportAsync(Student student)
        {
            return await Task.Run(() => new byte[0]); 
        }

        public async Task<byte[]> GenerateFeeStructureReportAsync(List<FeeStructure> feeStructures)
        {
            return await Task.Run(() => new byte[0]);
        }
    }
}