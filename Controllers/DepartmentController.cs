using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.DTO;
using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        ITIContext _context;
        public DepartmentController(ITIContext context)
        {
            _context = context;
        }
        [HttpGet("Count")] //api/department/details
        [Authorize]
        public ActionResult<List<DeptWithEmpCountDTO>> GetDeptDetails()
        {
            List<Department> depts =
                _context.departments.Include(d=>d.Emps).ToList();
            List<DeptWithEmpCountDTO> deptListDTO= 
                new List<DeptWithEmpCountDTO>();
            foreach (Department dept in depts)
            {
                DeptWithEmpCountDTO deptDTO = new DeptWithEmpCountDTO();
                deptDTO.Id = dept.Id;
                deptDTO.Name = dept.Name;
                deptDTO.EmpCount = dept.Emps.Count( );
                deptListDTO.Add(deptDTO);
            }
            return deptListDTO;
            // return Ok(deptListDTO); IActionResult can also be used here
        }
         

        //api/department  
        [HttpGet]
        public IActionResult DisplayAllDept()
        {
            List<Department> depts = _context.departments.ToList();
            return Ok(depts);
        }

        [HttpGet]
        [Route("{id:int}")]//api/department/1
        public IActionResult GetByID(int id)
        {
            Department dept = _context.departments.FirstOrDefault(d=>d.Id==id);
            return Ok(dept);
        }

        [HttpGet("{name:alpha}")] //api/department/{name}
        public IActionResult GetByName(string name )
        {
            Department dept = _context.departments.FirstOrDefault(d=>d.Name==name);
            return Ok(dept);
        }




        //api/department Post
        [HttpPost]
        public IActionResult AddDept(Department dept)
        {
            _context.departments.Add(dept);
            _context.SaveChanges();
            //return Created($"http://localhost:10200/api/Department/{dept.Id}",dept);
            return CreatedAtAction("GetByID", new {id=dept.Id},dept);    
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateDept(int id,Department dept)
        {
            Department deptFromDB=
                _context.departments.FirstOrDefault(d=>d.Id ==id);

            if (deptFromDB == null)
            {
                return NotFound($"Department with id {id} not found");
            }
            else
            {
                deptFromDB.Name = dept.Name;
                deptFromDB.ManagerName = dept.ManagerName;
                _context.SaveChanges();
                return NoContent();
            }
        }
    }
}
