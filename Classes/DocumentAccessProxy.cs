using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt11_TRPO.Classes
{
    public interface IDocumentAccess
    {
        public void ReadFile(string filename);
    }
    public class DocumentAccessProxy:IDocumentAccess
    {
        private readonly User user;
        public DocumentAccessProxy (User _user)
        {
            user = _user;
        }
        public void ReadFile (string filename)
        {

        }
    }
}
