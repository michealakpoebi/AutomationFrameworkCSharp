using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automation_Framework.Src.Library.Utility
{
    public class FileUtil
    {
        private FileUtil()
        {
            throw new InvalidOperationException("This is a utility class and cannot be instantiated");
        }

        public static string GetDownloadPath()
        {
            string relativePath = Path.GetFullPath("");
            return Path.Combine(relativePath, "target", "Downloads");
        }

        public static void DeleteIfFileExist(string fileName)
        {
            string downloadsDir = GetDownloadPath();
            var listOfFiles = Directory.GetFiles(downloadsDir);

            if (listOfFiles != null && listOfFiles.Length > 0)
            {
                var existingFile = listOfFiles
                    .Where(file => File.Exists(file))
                    .FirstOrDefault(file => Path.GetFileName(file) == fileName);

                if (existingFile != null)
                {
                    File.Delete(existingFile);
                }
            }
        }
    }
}
