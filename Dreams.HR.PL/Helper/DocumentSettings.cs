namespace Dreams.HR.PL.Helper
{
    public static class DocumentSettings
    {
        public static string Upload(IFormFile file,string folderName)
        {
            // 1- Get Location of Folder
            string folderPath=Path.Combine(Directory.GetCurrentDirectory(), $"wwwroot\\files\\{folderName}");
            // 2- Get File Name and Make it Unique
            string fileName = $"{Guid.NewGuid()}{file.FileName}";
            // 3- Get File Path: FolderPath + FileName
            string filePath = Path.Combine(folderPath,fileName);
            // 4- Create File Stream
            using var FileStream = new FileStream(filePath,FileMode.Create);
            file.CopyTo(FileStream);
            return fileName;
        }
        public static void Delete(string fileName,string folderName)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), $"wwwroot\\files\\{folderName}", fileName);
            if(File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
