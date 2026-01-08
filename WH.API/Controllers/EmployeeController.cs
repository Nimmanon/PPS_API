using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WH.API.Context;
using WH.Models;
using WH.Models.ViewModels;

namespace WH.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly DataContext db;
        public EmployeeController(DataContext db) => this.db = db;

        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Employee>>> GetAll()
        {
            try
            {
                var items = await db.Employees.Where(w => w.IsActive).OrderBy(o => o.FirstName).ToListAsync();

                if (items.Count == 0) return Ok(new List<Employee>());
                return Ok(items);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpGet("GetById/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Employee>>> GetDataById(int id)
        {
            try
            {
                var item = await db.Employees.Where(w => w.Id == id).SingleOrDefaultAsync();

                if (item == null) return Ok(new Employee());
                return Ok(item);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpPost("Post")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<Employee>> Save(Employee item)
        {
            try
            {
                var employee = new Employee()
                {
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    EmployeeCode = item.EmployeeCode,
                    IsActive = true,
                    InputBy = item.InputBy,
                };
                db.Employees.Add(employee);
                await db.SaveChangesAsync();

                return Ok(employee);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpPut("Put")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<Employee>> Update(Employee item)
        {
            try
            {
                var employee = await db.Employees.FindAsync(item.Id);
                if (employee == null) return BadRequest();
                employee.FirstName = item.FirstName;
                employee.LastName = item.LastName;
                employee.EmployeeCode = item.EmployeeCode;
                employee.ModifyDate = DateTime.Now;
                employee.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(employee);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpPost("Delete")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<Employee>> Remove(ActionVM item)
        {
            try
            {
                var employee = await db.Employees.FindAsync(item.Id);
                if (employee == null) return BadRequest();

                employee.IsActive = false;
                employee.ModifyDate = DateTime.Now;
                employee.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(employee);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
