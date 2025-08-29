using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Driver.GridFS;
using System.Threading.Tasks;
using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class FileUploader
{
    private readonly IMongoDatabase database;
    private readonly GridFSBucket gridFSBucket;

    public FileUploader(IMongoDatabase db)
    {
        database = db;
        gridFSBucket = new GridFSBucket(database);
    }

    public async Task<string> UploadFileInChunksAsync(byte[] fileData, string fileName, int chunkSizeBytes = 1024 * 1024) // 1 MB chunks
    {
        try
        {
            int totalBytes = fileData.Length;
            int bytesUploaded = 0;

            using (var uploadStream = await gridFSBucket.OpenUploadStreamAsync(fileName))
            {
                while (bytesUploaded < totalBytes)
                {
                    int chunkSize = Math.Min(chunkSizeBytes, totalBytes - bytesUploaded);
                    byte[] chunk = new byte[chunkSize];
                    Array.Copy(fileData, bytesUploaded, chunk, 0, chunkSize);

                    await uploadStream.WriteAsync(chunk, 0, chunk.Length);
                    bytesUploaded += chunkSize;
                }

                await uploadStream.CloseAsync();
                return uploadStream.Id.ToString();
            }
        }
        catch (Exception ex)
        {
            Debug.Log("Error uploading file in chunks: " + ex.Message);
            return null;
        }
    }

    public async Task<byte[]> DownloadFileInChunksAsync(string fileId, int chunkSizeBytes = 1024 * 1024)
    {
        try
        {
            var objectId = new ObjectId(fileId);
            await using (var downloadStream = await gridFSBucket.OpenDownloadStreamAsync(objectId))
            {
                using (var memoryStream = new MemoryStream())
                {
                    byte[] buffer = new byte[chunkSizeBytes];
                    int bytesRead;
                    long totalBytesRead = 0;

                    // Read the file in chunks
                    while ((bytesRead = await downloadStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        Debug.Log($"Read {bytesRead} bytes");
                        await memoryStream.WriteAsync(buffer, 0, bytesRead);
                        totalBytesRead += bytesRead;
                    }

                    Debug.Log($"Download complete. Total size: {totalBytesRead} bytes");
                    return memoryStream.ToArray();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.Log($"Error downloading file in chunks: {ex.Message}");
            return null;
        }
    }

    public async Task<string> UpdateFileAsync(string fileId, byte[] newFileData, string newFileName = null, int chunkSizeBytes = 1024 * 1024)
    {
        try
        {
            // First, delete the existing file
            bool deleteSuccess = await DeleteFileAsync(fileId);
            if (!deleteSuccess)
            {
                Debug.LogError("Failed to delete the existing file. Update aborted.");
                return null;
            }

            // Use the existing file name if no new name is provided
            string fileNameToUse = newFileName ?? await GetFileNameAsync(fileId);
            if (fileNameToUse == null)
            {
                Debug.LogError("Failed to retrieve the original file name.");
                return null;
            }

            // Upload the new file with the same or a new name
            string newFileId = await UploadFileInChunksAsync(newFileData, fileNameToUse, chunkSizeBytes);

            if (newFileId != null)
            {
                Debug.Log("File updated successfully!");
                return newFileId;
            }
            else
            {
                Debug.LogError("Failed to upload the new file.");
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Error updating file: " + ex.Message);
            return null;
        }
    }

    public async Task<bool> DeleteFileAsync(string fileId)
    {
        try
        {
            ObjectId id = new ObjectId(fileId);
            await gridFSBucket.DeleteAsync(id);
            Debug.Log("File deleted successfully!");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError("Error deleting file: " + ex.Message);
            return false;
        }
    }

    public async Task<string> GetFileNameAsync(string fileId)
    {
        try
        {
            ObjectId id = new ObjectId(fileId);

            // Retrieve the file's metadata
            GridFSFileInfo fileInfo = await gridFSBucket.Find(Builders<GridFSFileInfo>.Filter.Eq("_id", id)).FirstOrDefaultAsync();

            if (fileInfo != null)
            {
                Debug.Log(fileInfo.Filename.ToString());
                return fileInfo.Filename.ToString();
            }
            else
            {
                Debug.LogWarning("File metadata or filename not found.");
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Error retrieving filename: " + ex.Message);
            return null;
        }
    }
}