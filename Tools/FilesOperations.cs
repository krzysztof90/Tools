using System.IO;

namespace Tools
{
    public static class FilesOperations
    {
        public static string GetUniqueFileName(string fileName)
        {
            string directory = Path.GetDirectoryName(fileName);
            string cleanFileName = Path.GetFileNameWithoutExtension(fileName);
            string fileExtension = Path.GetExtension(fileName);

            string newFileName = fileName;
            int number = 0;
            while (File.Exists(newFileName))
                newFileName = Path.Combine(directory, $"{cleanFileName} ({++number}){fileExtension}");
            return newFileName;
        }
    }
}
