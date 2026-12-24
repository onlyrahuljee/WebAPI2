using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SkSampleContractsLayer.Contracts.Interfaces;
using SkWebApiLayer.Controllers.Filters;

namespace SkWebApiLayer.Controllers
{
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        public readonly ISkAppService SkAppservice;

        public EmployeeController(ISkAppService skAppService)
        {
            SkAppservice = skAppService;
        }

        [HttpGet]
        public IActionResult GetEmployeeDataByName([FromQuery] PagingModel pagingModel, string name)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Please check the parameters");
            }

            var empData = SkAppservice.GetPagedEmployeeDataByName(name, pagingModel.PageSize, pagingModel.PageNo).ToList();

            if (!empData.Any())
            {
                return NotFound();
            }

            return Ok(empData);
        }

        //[Route("api/Employee/{id:int}")]
        //[HttpGet]
        //public IActionResult GetEmployeeDataById([FromQuery] PagingModel pagingModel, int id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest("Please check the parameters");
        //    }

        //    var empData = SkAppservice.GetPagedEmployeeDataById(id, pagingModel.PageSize, pagingModel.PageNo).ToList();

        //    if (!empData.Any())
        //    {
        //        return NotFound();
        //    }

        //    return Ok(empData);
        //}
    }
}
