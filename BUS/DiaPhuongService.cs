using DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class DiaPhuongService
    {
        QLTHContextDB db=new QLTHContextDB();
        public List<DiaPhuong> GetAll()
        {
            return db.DiaPhuongs.ToList();
        }
        public DiaPhuong FindById(string id)
        {
            return db.DiaPhuongs.FirstOrDefault(i => i.MaDP == id);
        }
        public void Them(DiaPhuong dp)
        {
            db.DiaPhuongs.Add(dp);
            db.SaveChanges();
        }
        public bool CapNhat(DiaPhuong dpm)
        {
            var dp = db.DiaPhuongs.FirstOrDefault(x => x.MaDP == dpm.MaDP);
            if (dp == null) return false;
            dp.TenDP = dpm.TenDP;
            dp.SoCaNhiemMoi = dpm.SoCaNhiemMoi;
            dp.MaTT = dpm.MaTT;
            db.SaveChanges();
            return true;
        }
        public bool SXGiam=true;
        public List<DiaPhuong> SapXep()
        {   
            if(SXGiam)
                return db.DiaPhuongs.OrderByDescending(x=>x.SoCaNhiemMoi).ToList();
            else return db.DiaPhuongs.OrderBy(x => x.SoCaNhiemMoi).ToList();
            
        }
        public List<DiaPhuong> NhomNguyCo()
        {
            return db.DiaPhuongs.Where(x=>x.MaTT!=1).ToList();
        }
        public List<DiaPhuong> NhomTT(int maTT)
        {
            return db.DiaPhuongs.Where(x => x.MaTT ==  maTT).ToList();
        }
    }
}
