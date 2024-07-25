using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLBanSach
{
    internal class LINQConnection
    {
        public static string strConn = "server=LAPTOP-RMIDBQOD\\SQLSERVER; " +
                                       "database = QLCUAHANGSACH; " +
                                       "uid = sa; " +
                                       "pwd = thanhtai^5904";
        private QLBSDataContext _db = new QLBSDataContext(strConn);
        public QLBSDataContext db {  get { return _db; } }
    } 
}
