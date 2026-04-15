using System.Text;
using System.Reflection;
using System.Diagnostics;
using BackendTestFramework.Constants;
using BackendTestFramework.Models.Enums;

namespace BackendTestFramework.Utils
{
    public class FilesHelper
    {
        private static readonly string _defaultEncoding = Tags.DefaultEncoding;
        private static readonly string _jsonExtension = FileExtensions.Json;

        public static string GetDefaultEncoding() => _defaultEncoding;

        public static void SaveFile(string fileName, string fileContent)
        {
            using (StreamWriter outputFile = new StreamWriter(fileName))
                outputFile.Write(fileContent);
        }

        public static string GetTestResourceFileJson(FileTypeEnum typeEnum, string controllerName, string folderName, string filename, Encoding encoding = null)
        {
            encoding = encoding ?? Encoding.GetEncoding(GetDefaultEncoding());
            string fullFolderName = string.IsNullOrEmpty(controllerName) ? folderName : $"{controllerName}.{folderName}";
            return GetResourceFile(typeEnum, fullFolderName, filename, _jsonExtension, encoding);
        }

        private static string GetFolderNameBaseByType(FileTypeEnum typeEnum)
        {
            return typeEnum switch
            {
                FileTypeEnum.Request => "RequestFiles",
                FileTypeEnum.Expected => "ResourceFiles",
                FileTypeEnum.TestData => "ResourceFiles",
                _ => "ResourceFiles",
            };
        }

        private static string GetResourceFile(FileTypeEnum typeEnum, string folderName, string fileName, string extension, Encoding encoding)
        {
            try
            {
                string result = string.Empty;
                var assemblyName = Assembly.GetExecutingAssembly().FullName;

                Assembly initialAssembly = (from f in new StackTrace().GetFrames()
                                            where f.GetMethod().ReflectedType.Assembly.FullName != assemblyName
                                            select f.GetMethod().ReflectedType.Assembly
                                            ).Distinct().First();

                string mainFolder = GetFolderNameBaseByType(typeEnum);
                string resourceName = $"{initialAssembly.GetName().Name}.{mainFolder}.{folderName}.{fileName}{extension}";

                using (Stream stream = initialAssembly.GetManifestResourceStream(resourceName))
                {
                    using (StreamReader sr = new StreamReader(stream, encoding))
                        result = sr.ReadToEnd();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("There was an error on JsonHelper -> GetResourceFile method. " + ex.Message + ex.StackTrace);
            }
        }

        public static Encoding GetEncodingByName(string name)
        {
            try
            {
                Encoding result = string.IsNullOrEmpty(name) ? Encoding.GetEncoding(GetDefaultEncoding()) : Encoding.GetEncoding(name);
                return result;
            }
            catch (ArgumentException)
            {
                return Encoding.GetEncoding(GetDefaultEncoding());
            }
        }
    }
}