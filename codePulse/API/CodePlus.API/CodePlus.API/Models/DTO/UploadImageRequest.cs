namespace CodePlus.API.Models.DTO
{
    public class UploadImageRequest
    {
        public string FileName { get; set; }
        public string Title { get; set; }
        public IFormFile File { get; set; }
    }
}
