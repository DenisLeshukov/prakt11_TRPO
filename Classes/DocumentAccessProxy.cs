using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt11_TRPO.Classes
{
    public class DocumentAccessProxy:IDocumentAccess
    {
        private readonly User user;
        private readonly DocumentReader reader;
        public DocumentAccessProxy (User _user, DocumentReader _reader)
        {
            user = _user;
            reader = _reader;
        }
        public string ReadFile(string filename) {

            if (!HasAccess(filename)) {
                return null;
            }
            return reader.ReadFile(filename);
        }
        public bool HasAccess(string filename)
        {
            string part
                = filename.Split('.')[1];
            
            if(user.Role == "guest")
            {
                if (part == "txt")
                {
                    return true;
                }
 
                if (part == "md") 
                    return false;
            }
            if(user.Role == "editor")
            {
                return true;
            }
            return false;
        }
    }
}
