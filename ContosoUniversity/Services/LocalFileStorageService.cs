
namespace ContosoUniversity.Services
{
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
            return $"~/Uploads/TeachingMaterials/{fileName}";
        }

        public void DeleteTeachingMaterial(string existingPath)
        {
            if (string.IsNullOrWhiteSpace(existingPath))
            {
                return;
            }

            try
            {
                var existingFilePath = HttpContext.Current.Server.MapPath(existingPath);
                if (File.Exists(existingFilePath))
                {
                    File.Delete(existingFilePath);
                }
            }
            catch (Exception)
            {
                // Swallow deletion exceptions to avoid breaking the main operation.
            }
        }
    }
}
