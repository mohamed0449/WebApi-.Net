using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BindingController : Controller
    {
        // api/binding/testPrimitive?age=20&name=John
        [HttpGet("{name:alpha}/{age:int}")]
        public IActionResult testPrimitive(int age, string? name)
        {
            return Ok($"Age: {age}, Name: {name}");
        }
        [HttpPost("{name}")]
        public IActionResult TestObj(Department dept,string name)
        {
            return Ok();
        }

        [HttpPost("{Id:int}/{Name:alpha}/{ManagerName:alpha}")]
        public IActionResult TestCustomBind([FromRoute]Department dept)
        {
            return Ok($"Id: {dept.Id}, Name: {dept.Name}, ManagerName: {dept.ManagerName}");
        }
    }
}
