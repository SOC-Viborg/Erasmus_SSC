namespace Erasmus_SSC.Models
{
    public class UserFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = default!;
        public string StoredPath { get; set; } = default!;
        public string FileType { get; set; } = default!;
        public int SizeBytes { get; set; }
        public DateTime UploadedAt { get; set; }
        public Categories Category { get; set; } = new();

        public bool IsDeleted { get; set; }
    }
}
