using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class Bclass
    {
        public int inserdata(string username, string password)
        {
            int i = 0;
            Dclass objd = new Dclass();
            objd.insertdata(username, password);
            return i;
        }

    }
}
