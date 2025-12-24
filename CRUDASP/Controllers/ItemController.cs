using Microsoft.AspNetCore.Mvc;
using CRUDASP.Controllers;

using CRUDASP.Models;
namespace CRUDASP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        static List<ItemModel> itemModels = new List<ItemModel>()
        {
            new ItemModel{ Id=1,Name="iphone12pro",Description= "good mobile phone"},
            new ItemModel{ Id=2,Name="iphone12promax",Description= "good mobile phone"},
            new ItemModel{ Id=3,Name="iphone12",Description= "good mobile phone"},
            new ItemModel{ Id=4,Name="iphone13",Description= "good mobile phone"}
        };
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(itemModels);
        }
        [HttpPost]
        public IActionResult AddItem( [FromBody]ItemModel itemobj)
        {
            itemModels.Add(itemobj);
            return Ok(itemModels);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateStudent([FromBody]int id, ItemModel itemobj)
        {
            var existingstudents = itemModels.FirstOrDefault(x => x.Id == id);
            if (existingstudents == null)
            {
                return NotFound("Item Not Found");
            }
            else
            {
                existingstudents.Id = itemobj.Id;
                existingstudents.Name = itemobj.Name;
                existingstudents.Description = itemobj.Description;
            }
            return Ok(itemModels);
        }
        [HttpDelete("{id}")]
        public IActionResult Deletestudents(int id )
        {
            var DeletingStudent = itemModels.FirstOrDefault(x => x.Id == id);
            if (DeletingStudent==null)
            {
                return NotFound("Student is not found");
            }
            else
            {
                itemModels.Remove(DeletingStudent);
            }
            return Ok(itemModels);
        }
    }
}