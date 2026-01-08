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
    public class UnitController : ControllerBase
    {
        private readonly DataContext db;
        public UnitController(DataContext db) => this.db = db;

        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Unit>>> GetAll()
        {
            try
            {
                var items = await db.Units.Where(w => w.IsActive).OrderBy(o => o.Name).ToListAsync();

                if (items.Count == 0) return Ok(new List<Unit>());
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
        public async Task<ActionResult<List<Unit>>> GetDataById(int id)
        {
            try
            {
                var item = await db.Units.Where(w => w.Id == id).SingleOrDefaultAsync();

                if (item == null) return Ok(new Unit());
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
        public async Task<ActionResult<Unit>> Save(Unit item)
        {
            try
            {
                var unit = new Unit()
                {
                    Name = item.Name,
                    Description = item.Description,
                    IsActive = true,
                    InputBy = item.InputBy,
                };
                db.Units.Add(unit);
                await db.SaveChangesAsync();

                return Ok(unit);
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
        public async Task<ActionResult<Unit>> Update(Unit item)
        {
            try
            {
                var unit = await db.Units.FindAsync(item.Id);
                if (unit == null) return BadRequest();

                unit.ModifyDate = DateTime.Now;
                unit.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(unit);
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
        public async Task<ActionResult<Unit>> Remove(ActionVM item)
        {
            try
            {
                var unit = await db.Units.FindAsync(item.Id);
                if (unit == null) return BadRequest();

                unit.IsActive = false;
                unit.ModifyDate = DateTime.Now;
                unit.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(unit);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
