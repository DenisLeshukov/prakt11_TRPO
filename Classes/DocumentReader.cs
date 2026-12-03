using System.IO;

namespace prakt11_TRPO.Classes
{
    public class DocumentReader:IDocumentAccess { 
        public string ReadFile(string filename)
        {
            return File.ReadAllText(filename);
        }
    }
}
