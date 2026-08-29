using System.Web;

namespace ContosoUniversity.Services
{
    public interface IFileStorageService
    {
        /// <summary>
        /// Saves a teaching material file and returns the blob name that identifies it in storage.
        /// </summary>
        string SaveTeachingMaterial(HttpPostedFileBase file, int courseId);

        /// <summary>
        /// Deletes a teaching material by its blob name. No-ops if the name is null/empty.
        /// </summary>
        void DeleteTeachingMaterial(string blobName);

        /// <summary>
        /// Downloads the raw bytes of a teaching material blob for proxy-serving through the application.
        /// Returns null if the blob does not exist.
        /// </summary>
        byte[] GetTeachingMaterialBytes(string blobName);
    }
}