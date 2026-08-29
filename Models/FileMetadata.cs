namespace FileUploadApi.Models
{
    public class FileMetadata
    {
        public int Id { get; set; }

        public string FileName { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadTimestamp { get; set; }

        public string BlobUrl { get; set; } = string.Empty;
    }
}