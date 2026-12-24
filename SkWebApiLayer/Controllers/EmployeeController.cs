using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SkSampleContractsLayer.Contracts.Interfaces;
using SkWebApiLayer.Controllers.Filters;

namespace SkWebApiLayer.Controllers
{
    [ApiController]
    [Route("api/employee/")]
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
    }
}
