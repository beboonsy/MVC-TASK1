namespace HealthCare.PL.Utilities
{
    public static class DocumentSettings
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB

        public static bool IsValidImage(IFormFile file, out string error)
        {
            error = string.Empty;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                error = "Only .jpg, .jpeg, .png, .gif and .webp images are allowed.";
                return false;
            }

            if (file.Length > MaxFileSize)
            {
                error = "The image must be 2 MB or smaller.";
                return false;
            }

            return true;
        }

        public static string UploadFile(IFormFile file, string folderName)
        {
            // 1. Create the folder path (wwwroot/Files/<folderName>)
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName);
            Directory.CreateDirectory(folderPath);

            // 2. Create a unique file name
            string fileName = $"{Guid.NewGuid()}-{Path.GetFileName(file.FileName).Replace(' ', '-')}";

            // 3. Create the file path
            string filePath = Path.Combine(folderPath, fileName);

            // 4. Copy the file to a file stream
            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            // 5. Return the file name
            return fileName;
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName, Path.GetFileName(fileName));

            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
