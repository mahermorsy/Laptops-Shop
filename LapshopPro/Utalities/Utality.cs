namespace LapshopPro.Utalities
{
    public static class Utality
    {

        public static async Task<string> UploadImage(List<IFormFile> files,string Foldername)
        {
            if (files == null || files.Count == 0)
                return string.Empty;

            string uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "Uploads",
                Foldername
            );

            // تأكيد وجود المسار
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    string imageName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    string filePath = Path.Combine(uploadsFolder, imageName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    return imageName; // لو عايز صورة واحدة فقط
                }
            }

            return string.Empty;
        }
    }
}
