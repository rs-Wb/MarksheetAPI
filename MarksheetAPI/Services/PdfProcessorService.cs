using Microsoft.AspNetCore.Http;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using QRCoder;
using System.Drawing;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

// Type aliases to resolve ambiguous reference for PdfDocument
using PdfSharpPdfDocument = PdfSharpCore.Pdf.PdfDocument;
using PdfPigPdfDocument = UglyToad.PdfPig.PdfDocument;

namespace MarksheetAPI.Services
{
    public class PdfProcessorService
    {
        // --- MODIFICATION 1: Renamed the offset variable for clarity ---
        private static readonly double qrCodeWidth = 100; // points
        private static readonly double qrCodeHeight = 100; // points
        private static readonly double offsetXFromLeft = 30; // points
        private static readonly double offsetYFromTop = 30; // points

        public async Task<string> ProcessMarksheetPdfAsync(IFormFile inputFile, string collegeUrl)
        {
            var intermediateFilePaths = new List<string>();
            string tempProcessingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempProcessingPath);

            var tempFilePath = Path.Combine(tempProcessingPath, "original.pdf");
            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await inputFile.CopyToAsync(stream);
            }

            try
            {
                using (var pdfPigDocument = PdfPigPdfDocument.Open(tempFilePath))
                {
                    for (int i = 0; i < pdfPigDocument.NumberOfPages; i++)
                    {
                        var pageNumber = i + 1;
                        Console.WriteLine($"\nProcessing page {pageNumber}...");

                        string pageText = pdfPigDocument.GetPage(pageNumber).Text;
                        (string name, string studentId, string prn) = ExtractStudentData(pageText);

                        if (string.IsNullOrEmpty(studentId))
                        {
                            Console.WriteLine($"Warning: Could not extract Student ID from page {pageNumber}. Skipping.");
                            continue;
                        }

                        Console.WriteLine($" Extracted - Name: '{name}', Student ID: '{studentId}', PRN: '{prn}'");

                        var baseUrl = collegeUrl.TrimEnd('/');
                        var verificationUrl = $"{baseUrl}/{studentId}";
                        string qrContent = $"Name: {name}, Student ID: {studentId}, PRN: {prn}, Url: {verificationUrl}";

                        using (var inputDocumentForPage = PdfReader.Open(tempFilePath, PdfDocumentOpenMode.Import))
                        using (var outputDocument = new PdfSharpPdfDocument())
                        {
                            PdfPage newPage = outputDocument.AddPage(inputDocumentForPage.Pages[i]);
                            XGraphics gfx = XGraphics.FromPdfPage(newPage);

                            byte[] qrCodeBytes = GenerateQrCode(qrContent);
                            using (MemoryStream qrStream = new MemoryStream(qrCodeBytes))
                            {
                                XImage qrCodeImage = XImage.FromStream(() => qrStream);

                                // --- MODIFICATION 2: Changed the calculation for the 'x' coordinate ---
                                // The new 'x' is just the offset from the left edge.
                                double x = offsetXFromLeft;
                                double y = offsetYFromTop;
                                gfx.DrawImage(qrCodeImage, x, y, qrCodeWidth, qrCodeHeight);
                            }

                            string intermediateFileName = $"{studentId}.pdf";
                            string intermediateFilePath = Path.Combine(tempProcessingPath, intermediateFileName);

                            outputDocument.Save(intermediateFilePath);
                            intermediateFilePaths.Add(intermediateFilePath);
                            Console.WriteLine($" Successfully created intermediate file: {intermediateFilePath}");
                        }
                    }
                }

                if (intermediateFilePaths.Count > 0)
                {
                    using (var mergedDocument = new PdfSharpPdfDocument())
                    {
                        foreach (var filePath in intermediateFilePaths.OrderBy(f => f))
                        {
                            using (var sourceDocument = PdfReader.Open(filePath, PdfDocumentOpenMode.Import))
                            {
                                foreach (var page in sourceDocument.Pages)
                                {
                                    mergedDocument.AddPage(page);
                                }
                            }
                        }

                        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ProcessedMarksheets");
                        Directory.CreateDirectory(outputDirectory);

                        string finalOutputFileName = $"processed_{Guid.NewGuid()}.pdf";
                        string finalOutputFilePath = Path.Combine(outputDirectory, finalOutputFileName);

                        mergedDocument.Save(finalOutputFilePath);
                        Console.WriteLine($"Successfully merged all pages into: {finalOutputFilePath}");

                        return finalOutputFileName;
                    }
                }

                return null;
            }
            finally
            {
                if (Directory.Exists(tempProcessingPath))
                {
                    Directory.Delete(tempProcessingPath, true);
                }
            }
        }

        private (string Name, string StudentId, string PRN) ExtractStudentData(string pageText)
        {
            string name = string.Empty;
            string studentId = string.Empty;
            string prn = string.Empty;

            string dataLinePattern = @"(\d{4})(\d{16})SC\/\d+\s*([\w\s\/]+?)(?:January|February|March|April|May|June|July|August|September|October|November|December),\s*\d{4}";
            Match dataMatch = Regex.Match(pageText, dataLinePattern, RegexOptions.IgnoreCase);

            if (dataMatch.Success)
            {
                studentId = dataMatch.Groups[1].Value.Trim();
                prn = dataMatch.Groups[2].Value.Trim();
                name = dataMatch.Groups[3].Value.Trim();
                if (name.StartsWith('/')) name = name.Substring(1).Trim();
            }
            return (name, studentId, prn);
        }

        private byte[] GenerateQrCode(string content)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] qrCodeImage = qrCode.GetGraphic(20);
                    return qrCodeImage;
                }
            }
        }
    }
}
