using System.IO;

namespace prakt11_TRPO.Classes
{
    public class DocumentAccessFacade  {
        private readonly IDocumentAccess documentAccess;
        private readonly User user;
        private DocumentReader reader = new DocumentReader();
        public DocumentAccessFacade(User _user)
        {
            user = _user;
            
            documentAccess = new DocumentAccessProxy(user,reader);

        }
        public List<string> GetListFiles(string path)
        {
            List<string> filenames = new List<string>();

            var files = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
                         .Select(Path.GetFileName)
                         .ToList();

            Console.WriteLine($"Найдено файлов: {files.Count}");
            return filenames;
            

        }
        public string Open(string filename)
        {
            return documentAccess.ReadFile(filename);
        }
        


    }
}
