using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace ReXReportBuilder.Converter;

public class GoogleDriveConverter : ReportConverter
{
    public void Convert()
    {
       UserCredential credential;

            using (var stream = new FileStream("credentials.json", FileMode.Open, FileAccess.Read))
            {
                var credPath = Path.Combine(Directory.GetCurrentDirectory(), "token.json");
                credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.Load(stream).Secrets,
                    new string[] { DriveService.ScopeConstants.Drive },
                    "user",
                    CancellationToken.None,
                    new FileDataStore(credPath, true)).Result;
            }

            // Create Drive API service.
            var service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "Google Drive API Example",
            });

            // Upload PowerPoint file
            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = "input.pptx",
                MimeType = "application/vnd.google-apps.presentation"
            };
            FilesResource.CreateMediaUpload request;
            using (var stream = new FileStream("input.pptx", FileMode.Open))
            {
                request = service.Files.Create(fileMetadata, stream, "application/vnd.google-apps.presentation");
                request.Upload();
            }
            var file = request.ResponseBody;

            // Convert to PDF
            var exportRequest = service.Files.Export(file.Id, "application/pdf");
            var streamResult = new MemoryStream();
            exportRequest.Download(streamResult);

            // Save PDF to file
            using (var fileStream = new FileStream("output.pdf", FileMode.Create, FileAccess.Write))
            {
                streamResult.Seek(0, SeekOrigin.Begin);
                streamResult.CopyTo(fileStream);
            }

            Console.WriteLine("Conversion completed successfully!");
        }
}
