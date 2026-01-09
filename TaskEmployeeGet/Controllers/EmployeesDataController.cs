using Microsoft.AspNetCore.Mvc;
using TaskEmployeeGet.Model;
using System.Collections.Generic;

namespace TaskEmployeeGet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesDataController:ControllerBase
    {
        private static List<EmployeesData> datas = new List<EmployeesData>()
        {
            new EmployeesData{Id=1,Name="Swalih",Department="DotNetDeveloper",Salary=50000},
            new EmployeesData{Id=2,Name="Rihan",Department="GoDeveloper",Salary=40000},
            new EmployeesData{Id=3,Name="Rashad",Department="MernDeveloper",Salary=30000},
            new EmployeesData{Id=4,Name="Aswin",Department="DA",Salary=25000}
        };
        [HttpGet]
        public IActionResult GetAllData()
        {
            if (datas.Count == 0)
            {
                return NotFound("No datas");
            }
            return Ok(datas);
        }
        [HttpPost]
        public IActionResult AddDatas(EmployeesData emdata)
        {
            datas.Add(emdata);
            return Ok(datas);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateData(int id,EmployeesData updatedata)
        {
            var data = datas.FirstOrDefault(x => x.Id == id);
            if (data == null)
            {
                return NotFound("NoData");
            }

            data.Name = updatedata.Name;
            data.Department = updatedata.Department;
            data.Salary = updatedata.Salary;

            return Ok(data);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteData(int id)
        {
            var emd = datas.FirstOrDefault(x => x.Id == id);
            if (emd == null)
            {
                return NotFound();
            }
            datas.Remove(emd);
            return Ok(emd);
        }
    }
}
