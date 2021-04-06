using Microsoft.AspNetCore.Http;
using System;
using System.IO;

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
                return fileName + extenstion;
            }
            return null;
        }

        public static bool Delete(string webRootPath, string fileName)
        {
            string uploadPath = webRootPath + StaticContent.PersonnelImageFolder;
            var ImagePath = Path.Combine(uploadPath, fileName);

            try
            {
                if (File.Exists(ImagePath))
                    File.Delete(ImagePath);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }
    }
}
