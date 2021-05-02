using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Net;

namespace Hanyco.Coop.Helpers
{
    public static class ImageFileHelper
    {
        public static string Save(string webRootPath, IFormFile file, string fileName = "")
        {

            string uploadPath = webRootPath + StaticContent.PersonnelImageFolder;

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            if (string.IsNullOrWhiteSpace(fileName))
                fileName = Path.GetRandomFileName();

            if (file != null)
            {
                string extenstion = Path.GetExtension(file.FileName);

                using (var fileStream = new FileStream(Path.Combine(uploadPath, fileName + extenstion), FileMode.Create))
                {
                    file.CopyTo(fileStream);


                }
                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    try
                    {


                        var Sharepoint = new HanycoSharepointServiceReference.ImagingSoapClient(HanycoSharepointServiceReference.ImagingSoapClient.EndpointConfiguration.ImagingSoap);
                        var uploadRequest = new HanycoSharepointServiceReference.UploadRequest();
                        uploadRequest.Body = new HanycoSharepointServiceReference.UploadRequestBody();

                        Sharepoint.ClientCredentials.UserName.UserName = "bamasi@hanyco.net";
                        Sharepoint.ClientCredentials.UserName.Password = "R0st@m321";

                        Sharepoint.ClientCredentials.Windows.ClientCredential = new NetworkCredential() { UserName = "bamasi", Password = "R0st@m321", Domain = "hanyco.net" };


                        uploadRequest.Body.fileName = fileName;
                        uploadRequest.Body.bytes = fileBytes;
                        uploadRequest.Body.fOverWriteIfExist = true;
                        uploadRequest.Body.strListName = "Attachment";
                        uploadRequest.Body.strFolder = "A";
                        _ = Sharepoint.Upload(uploadRequest);
                    }
                    catch (Exception ex)
                    {

                        Console.WriteLine(ex.Message);
                    }
                }

                return fileName + extenstion;
            }
            return null;
        }
        public static bool RenameFile(string webRootPath, string oldFileName, string newFileName)
        {
            string uploadPath = webRootPath + StaticContent.PersonnelImageFolder;
            File.Move(Path.Combine(uploadPath, oldFileName), Path.Combine(uploadPath, newFileName));

            return true;
        }

        public static bool Delete(string webRootPath, string fileName)
        {
            string uploadPath = webRootPath + StaticContent.PersonnelImageFolder;
            var ImagePath = Path.Combine(uploadPath, fileName);

            try
            {
                if (File.Exists(ImagePath))
                    File.Delete(ImagePath);

                var Sharepoint = new HanycoSharepointServiceReference.ImagingSoapClient(new HanycoSharepointServiceReference.ImagingSoapClient.EndpointConfiguration());

                Sharepoint.ClientCredentials.Windows.ClientCredential = new NetworkCredential() { UserName = "bamasi", Password = "R0st@m321", Domain = "hanyco.net" };

                var deleteRequest = new HanycoSharepointServiceReference.DeleteRequest();
                deleteRequest.Body = new HanycoSharepointServiceReference.DeleteRequestBody();
                var arrayString = new HanycoSharepointServiceReference.ArrayOfString();
                arrayString.Add(fileName);
                deleteRequest.Body.itemFileNames = arrayString;
                deleteRequest.Body.strListName = "Attachment";
                deleteRequest.Body.strFolder = "A";
                Sharepoint.Delete(deleteRequest);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }
    }
}
