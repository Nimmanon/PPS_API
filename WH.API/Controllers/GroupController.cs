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
    public class GroupController : ControllerBase
    {
        private readonly DataContext db;
        public GroupController(DataContext db) => this.db = db;

        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Group>>> GetAll()
        {
            try
            {
                var items = await db.Groups.Where(w => w.IsActive).OrderBy(o => o.Name).ToListAsync();

                if (items.Count == 0) return Ok(new List<Group>());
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
        public async Task<ActionResult<List<Location>>> GetDataById(int id)
        {
            try
            {
                var item = await db.Groups.Where(w => w.Id == id).SingleOrDefaultAsync();

                if (item == null) return Ok(new Location());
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
        public async Task<ActionResult<Group>> Save(Group item)
        {
            try
            {
                var group = new Group()
                {
                    Name = item.Name,
                    Description = item.Description,
                    IsActive = true,
                    InputBy = item.InputBy,
                };
                db.Groups.Add(group);
                await db.SaveChangesAsync();

                return Ok(group);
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
        public async Task<ActionResult<Group>> Update(Group item)
        {
            try
            {
                var group = await db.Groups.FindAsync(item.Id);
                if (group == null) return BadRequest();
                group.Name = item.Name;
                group.Description = item.Description;
                group.ModifyDate = DateTime.Now;
                group.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(group);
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
        public async Task<ActionResult<Group>> Remove(ActionVM item)
        {
            try
            {
                var group = await db.Groups.FindAsync(item.Id);
                if (group == null) return BadRequest();

                group.IsActive = false;
                group.ModifyDate = DateTime.Now;
                group.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(group);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
