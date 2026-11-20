using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Global.Helpers
{
    public static class ImageHandler
    {
        public static string ImagesLocation = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

        public static void DeleteImageFile(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }

        public static bool CopyImageToImagesFile(ref string SourceFilePath)
        {
            string DestinationFile = ImagesLocation;
            if (!CreateFoulderIfNotExisted(DestinationFile))
                return false;
            //SourceFilePath must be updated after checking Copy Success first
            string ImagePath = DestinationFile + ReplaceFileNameWithGuidWithExt(SourceFilePath);

            try
            {
                File.Copy(SourceFilePath, ImagePath);
            }
            catch
            {
                return false;
            }
            SourceFilePath = ImagePath;
            return true;

        }

        public static bool CreateFoulderIfNotExisted(string FoulderPath)
        {
            if (!Directory.Exists(FoulderPath))
            {
                Directory.CreateDirectory(FoulderPath);
                return true;
            }
            else
                return true;
        }

        public static string ReplaceFileNameWithGuidWithExt(string FileName)
        {

            //To seperate (Name , Ext) to replace Name with Guid then add Ext
            FileInfo fi = new FileInfo(FileName);
            string ext = fi.Extension;
            FileName = GenerateGuid() + ext;
            return FileName;
        }

        public static string GenerateGuid()
        {
            Guid newGuid = Guid.NewGuid();
            return newGuid.ToString();
        }
         

    }
}
