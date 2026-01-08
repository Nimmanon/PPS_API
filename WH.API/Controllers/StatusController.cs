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
    public class StatusController : ControllerBase
    {
        private readonly DataContext db;
        public StatusController(DataContext db) => this.db = db;

        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Status>>> GetAll()
        {
            try
            {
                var items = await db.Statuses.Where(w => w.IsActive).OrderBy(o => o.Name).ToListAsync();

                if (items.Count == 0) return Ok(new List<Status>());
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
        public async Task<ActionResult<List<Status>>> GetDataById(int id)
        {
            try
            {
                var item = await db.Statuses.Where(w => w.Id == id).SingleOrDefaultAsync();

                if (item == null) return Ok(new Status());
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
        public async Task<ActionResult<Status>> Save(Status item)
        {
            try
            {
                var itemstatus = new Status()
                {
                    Name = item.Name,
                    Description = item.Description,
                    Value = item.Value,
                    IsActive = true,
                    InputBy = item.InputBy,
                };
                db.Statuses.Add(itemstatus);
                await db.SaveChangesAsync();

                return Ok(itemstatus);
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
        public async Task<ActionResult<Status>> Update(Status item)
        {
            try
            {
                var itemstatus = await db.Statuses.FindAsync(item.Id);
                if (itemstatus == null) return BadRequest();
                itemstatus.Name = item.Name;
                itemstatus.Description = item.Description;
                itemstatus.ModifyDate = DateTime.Now;
                itemstatus.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(itemstatus);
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
        public async Task<ActionResult<Status>> Remove(ActionVM item)
        {
            try
            {
                var itemstatus = await db.Statuses.FindAsync(item.Id);
                if (itemstatus == null) return BadRequest();

                itemstatus.IsActive = false;
                itemstatus.ModifyDate = DateTime.Now;
                itemstatus.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(itemstatus);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
