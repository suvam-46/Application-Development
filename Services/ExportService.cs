using JournalApp.Models;

using System.IO;

using System.Net;

using System.Text.RegularExpressions;

// Aliases to prevent "Ambiguous Reference" errors with Microsoft.Maui

using iTextDocument = iTextSharp.text.Document;

using iTextParagraph = iTextSharp.text.Paragraph;

using iTextFontFactory = iTextSharp.text.FontFactory;

using iTextPdfWriter = iTextSharp.text.pdf.PdfWriter;

using iTextBaseColor = iTextSharp.text.BaseColor;

using iTextPageSize = iTextSharp.text.PageSize;

using iTextElement = iTextSharp.text.Element;



namespace JournalApp.Services

{

    public class ExportService

    {

        public async Task<string> GenerateSingleEntryPdf(JournalEntry entry)

        {

            return await Task.Run(() =>

            {

                // Create a unique file path in the app's cache

                string fileName = $"Journal_{entry.Id}_{DateTime.Now:yyyyMMdd}.pdf";

                string targetFile = Path.Combine(FileSystem.CacheDirectory, fileName);



                using (FileStream fs = new FileStream(targetFile, FileMode.Create))

                {

                    // Initialize the PDF Document using the Alias

                    iTextDocument document = new iTextDocument(iTextPageSize.A4, 50, 50, 50, 50);

                    iTextPdfWriter writer = iTextPdfWriter.GetInstance(document, fs);

                   

                    document.Open();



                    // --- 1. Fonts Setup ---

                    var titleFont = iTextFontFactory.GetFont(iTextFontFactory.HELVETICA_BOLD, 22);

                    var metaFont = iTextFontFactory.GetFont(iTextFontFactory.HELVETICA_OBLIQUE, 10, iTextBaseColor.DARK_GRAY);



                    // --- 2. Add Title & Metadata ---

                    document.Add(new iTextParagraph(entry.Title, titleFont));

                    document.Add(new iTextParagraph($"Created on: {entry.CreatedAt:f}", metaFont));

                    document.Add(new iTextParagraph($"Current Mood: {entry.PrimaryMood}", metaFont));

                   

                    // Add a horizontal line separator

                    var line = new iTextSharp.text.pdf.draw.LineSeparator(1f, 100f, iTextBaseColor.LIGHT_GRAY, iTextElement.ALIGN_CENTER, -2);

                    document.Add(new iTextSharp.text.Chunk(line));

                    document.Add(new iTextParagraph("\n"));



                    // --- 3. Content Section (HTML to PDF) ---

                    // XMLWorker is very strict; we wrap the content and ensure it's treated as XHTML

                    // This is what makes Bold and Italic work in the final file.

                    string htmlBody = $"<div style='font-family:Helvetica; font-size:12pt; line-height:1.5;'>{entry.Content}</div>";

                   

                    try

                    {

                        using (var sr = new StringReader(htmlBody))

                        {

                            iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);

                        }

                    }

                    catch (Exception)

                    {

                        // Fallback: If HTML is malformed, strip tags and add as plain text to prevent crash

                        string plainText = Regex.Replace(entry.Content, "<.*?>", string.Empty);

                        document.Add(new iTextParagraph(WebUtility.HtmlDecode(plainText)));

                    }



                    document.Close();

                }



                return targetFile;

            });

        }

    }

} 