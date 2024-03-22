using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace ReXReportBuilder.Converter;

public class GoogleDriveConverter : IPdfConverterStrategy
{
    public MemoryStream ConvertPptxToPdf(Stream pptStream)
    {
        var tokenResponse = new TokenResponse
        {
            AccessToken = "...",
            RefreshToken = "...",
        };
        var apiCodeFlow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets
            {
                ClientId = "...",
                ClientSecret = "..."
            },
            Scopes = new[] { DriveService.ScopeConstants.Drive },
            DataStore = new FileDataStore("ReX")
        });

        var credential = new UserCredential(apiCodeFlow, "somayajimanik@gmail.com", tokenResponse);
            
        var service = new DriveService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = credential,
            ApplicationName = "ReX",
        });

        // Upload PowerPoint file
        var fileMetadata = new Google.Apis.Drive.v3.Data.File()
        {
            Name = "input.pptx",
            MimeType = "application/vnd.google-apps.presentation"
        };
        FilesResource.CreateMediaUpload request;
        request = service.Files.Create(fileMetadata, pptStream, "application/vnd.google-apps.presentation");
        request.Upload();
        var file = request.ResponseBody;

        // Convert to PDF
        var exportRequest = service.Files.Export(file.Id, "application/pdf");
        var streamResult = new MemoryStream();
        exportRequest.Download(streamResult);

        return streamResult;
    }

    public MemoryStream ConvertDocxToPdf(Stream stream)
    {
        throw new NotImplementedException();
    }
}
