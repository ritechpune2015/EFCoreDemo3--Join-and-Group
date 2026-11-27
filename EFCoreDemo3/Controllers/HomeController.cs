using EFCoreDemo3.Context;
using EFCoreDemo3.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EFCoreDemo3.Controllers
{
    public class HomeController : Controller
    {
        CompanyContext cc;
        public HomeController(CompanyContext tcc)
        {
            this.cc = tcc;
        }
        public IActionResult Index()
        {
            var res = this.cc.Emps.ToList();
            return View(res);
        }

        public IActionResult EmpList()
        {
            //emp info + deptname


            //var v = from t in this.cc.Emps
            //        join t1 in this.cc.Dept
            //        on t.DeptID equals t1.DID
            //        select new EmpVM { 
            //         EID=  t.EmpID,
            //         EName= t.EmpName,
            //         Email=  t.EmailID,
            //         MNo= t.MobileNo,
            //         Sal= t.Salary,
            //         DName= t1.DeptName
            //        };

            var v = from t in this.cc.Emps
                    join t1 in this.cc.Dept
                    on t.DeptID equals t1.DID
                    join t2 in this.cc.Areas
                    on t1.AreaID equals t2.AreaID
                    select new EmpVM
                    {
                        EID = t.EmpID,
                        EName = t.EmpName,
                        Email = t.EmailID,
                        MNo = t.MobileNo,
                        Sal = t.Salary,
                        DName = t1.DeptName,
                        AreaName= t2.AreaName,
                    };

            return View(v.ToList());
        }

        public IActionResult GetJoin()
        {
            //var res = from t in this.cc.ATbls
            //          join t1 in this.cc.BTbls
            //          on t.AID equals t1.AID
            //          select new ABVM
            //          {
            //            AID=  t.AID,
            //            AName=  t.AName,
            //             BID= t1.BID,
            //             BName= t1.BName
            //          };

            var left = from t in this.cc.ATbls
                       join t1 in this.cc.BTbls
                       on t.AID equals t1.AID into data
                       from t2 in data.DefaultIfEmpty()
                       select new ABVM
                       {
                           AID = t.AID,
                           AName = t.AName,
                           BID = t2.BID,
                           BName = t2.BName
                       };


            var right = from t in this.cc.BTbls
                       join t1 in this.cc.ATbls
                       on t.AID equals t1.AID into data
                       from t2 in data.DefaultIfEmpty()
                       select new ABVM
                       {
                           AID = t2.AID,
                           AName = t2.AName,
                           BID = t.BID,
                           BName = t.BName
                       };

            var full = left.Union(right);

            return View(full.ToList());
        }

        public IActionResult GetGroupJoin()
        {
            var v = from t in this.cc.Emps
                    join t1 in this.cc.Dept
                    on t.DeptID equals t1.DID
                    join t2 in this.cc.Areas
                    on t1.AreaID equals t2.AreaID
                    group t by t2.AreaName into g
                    select new AreaSummaryVM
                    {
                        AreaName = g.Key,
                        NoEmps = g.Count(),
                        TotalSalary = g.Sum(p => p.Salary)
                    };
            return View(v.ToList());
                      
                       
        }
    }
}
