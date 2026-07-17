using System;
using System.Configuration;
using System.IO;
using System.Web;
using Azure.Identity;
using Azure.Storage.Blobs;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// Azure Blob Storage implementation of IFileStorageService.
    /// Replaces the local file system storage (LocalFileStorageService) with Azure Blob Storage,
    /// using DefaultAzureCredential (Managed Identity) for authentication.
    /// Per KB Rule 26: BlobServiceClient is stored as a static readonly field to ensure singleton lifetime.
    /// </summary>
    public class AzureBlobStorageService : IFileStorageService
    {
        // Per KB Rule 26: BlobServiceClient is thread-safe and must be reused as a singleton.
        // Static initialization ensures a single instance is created for the lifetime of the application.
        private static readonly BlobServiceClient _blobServiceClient;
        private static readonly string _containerName;

        static AzureBlobStorageService()
        {
            var storageAccountName = ConfigurationManager.AppSettings["StorageAccountName"];
            if (string.IsNullOrWhiteSpace(storageAccountName))
            {
                throw new InvalidOperationException(
                    "AppSettings key 'StorageAccountName' is not configured. " +
                    "Set it to your Azure Storage account name in Web.config.");
            }

            _containerName = ConfigurationManager.AppSettings["BlobContainerName"] ?? "teaching-materials";

            // Per KB Rule 23: use URI-based constructor with DefaultAzureCredential (Managed Identity).
            // Never use a connection-string constructor — that embeds shared keys and bypasses RBAC.
            var serviceUri = new Uri($"https://{storageAccountName}.blob.core.windows.net");
            _blobServiceClient = new BlobServiceClient(serviceUri, new DefaultAzureCredential());
        }

        /// <inheritdoc/>
        public string SaveTeachingMaterial(HttpPostedFileBase file, int courseId)
        {
            var fileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            var blobName = $"course_{courseId}_{Guid.NewGuid()}{fileExtension}";

            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            // Per KB Rule 24: use CreateIfNotExistsAsync for idempotent container creation.
            containerClient.CreateIfNotExists();

            var blobClient = containerClient.GetBlobClient(blobName);

            using (var stream = file.InputStream)
            {
                // Per KB Rule 17: unconditional overwrite to preserve source upload semantics
                // (the original code always overwrote via SaveAs on a unique file name).
                // MIGRATION NOTE: unconditional overwrite — matches original SaveAs semantics.
                blobClient.Upload(stream, overwrite: true);
            }

            // Return the blob name (not the full URL) so callers can reference the blob
            // without storing expiring SAS tokens. Use GetTeachingMaterialBytes to serve content.
            return blobName;
        }

        /// <inheritdoc/>
        public void DeleteTeachingMaterial(string blobName)
        {
            if (string.IsNullOrWhiteSpace(blobName))
            {
                return;
            }

            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(blobName);
                blobClient.DeleteIfExists();
            }
            catch (Exception)
            {
                // Swallow deletion exceptions to avoid breaking the main operation,
                // preserving the same defensive behavior as the original LocalFileStorageService.
            }
        }

        /// <inheritdoc/>
        public byte[] GetTeachingMaterialBytes(string blobName)
        {
            if (string.IsNullOrWhiteSpace(blobName))
            {
                return null;
            }

            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(blobName);

                // Per KB Rule 19: download blobs through the authenticated SDK client.
                // Per KB Rule 18: wrap DownloadStreamingAsync in a using statement to avoid connection leaks.
                using (var ms = new MemoryStream())
                {
                    blobClient.DownloadTo(ms);
                    return ms.ToArray();
                }
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 404)
            {
                // Blob does not exist — return null so the caller can handle gracefully.
                return null;
            }
        }
    }
}
