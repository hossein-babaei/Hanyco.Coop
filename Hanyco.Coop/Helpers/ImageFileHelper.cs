using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;

namespace Hanyco.Coop.Helpers
{
    public static class ImageFileHelper
    {
        public static string Save(string webRootPath, IFormFileCollection files)
        {

            string uploadPath = webRootPath + StaticContent.PersonnelImageFolder;
            string fileName = Guid.NewGuid().ToString();
            string extenstion = string.Empty;
            if (files.Any())
            {
                extenstion = Path.GetExtension(files[0].FileName);

                using (var fileStream = new FileStream(Path.Combine(uploadPath, fileName + extenstion), FileMode.Create))
                {
                    files[0].CopyTo(fileStream);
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
