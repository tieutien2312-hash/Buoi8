using DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class TrangThaiService
    {
        QLTHContextDB db = new QLTHContextDB();
        public List<TrangThai> GetAll()
        {
            return db.TrangThais.ToList();
        }
        public TrangThai FindById(int id)
        {
            return db.TrangThais.FirstOrDefault(i => i.MaTT == id);
        }        
        
    }
}
