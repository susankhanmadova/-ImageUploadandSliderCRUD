using WebApplication9.Models;

namespace WebApplication9.Helper.Image
{
    public static class FileUpload
    {
        public static string SaveImage(this IFormFile ImageFile ,string folder,IWebHostEnvironment env  )
        {
            string path = Path.Combine(env.WebRootPath, folder);
            string fileName = Guid.NewGuid().ToString() + ImageFile.FileName;
            string fullPath = Path.Combine(path, fileName);
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                ImageFile.CopyTo(stream);
            }
           
            return "fileName";
        }
    }
}
