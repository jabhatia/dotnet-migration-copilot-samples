
using System;
using System.IO;
using System.Web;

namespace ContosoUniversity.Services
{
    // MIGRATION NOTE: This class has been superseded by AzureBlobStorageService.
    // It is retained here only for reference; it is no longer used by any controller.
    [Obsolete("Use AzureBlobStorageService instead. This class stores files on the local file system and is not suitable for cloud deployments.")]
    public class LocalFileStorageService : IFileStorageService
    {
        private const string UploadsFolder = "~/Uploads/TeachingMaterials/";

        public string SaveTeachingMaterial(HttpPostedFileBase file, int courseId)
        {
            var fileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            var fileName = $"course_{courseId}_{Guid.NewGuid()}{fileExtension}";
            var uploadsPath = HttpContext.Current.Server.MapPath(UploadsFolder);

            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var filePath = Path.Combine(uploadsPath, fileName);
            file.SaveAs(filePath);
            return fileName;
        }

        public void DeleteTeachingMaterial(string blobName)
        {
            if (string.IsNullOrWhiteSpace(blobName))
            {
                return;
            }

            try
            {
                var filePath = HttpContext.Current.Server.MapPath($"{UploadsFolder}{blobName}");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception)
            {
                // Swallow deletion exceptions to avoid breaking the main operation.
            }
        }

        public byte[] GetTeachingMaterialBytes(string blobName)
        {
            if (string.IsNullOrWhiteSpace(blobName))
            {
                return null;
            }

            try
            {
                var filePath = HttpContext.Current.Server.MapPath($"{UploadsFolder}{blobName}");
                if (File.Exists(filePath))
                {
                    return File.ReadAllBytes(filePath);
                }
            }
            catch (Exception)
            {
                // Swallow exceptions.
            }

            return null;
        }
    }
}
