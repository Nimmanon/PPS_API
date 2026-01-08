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
    public class WarehouseController : ControllerBase
    {
        private readonly DataContext db;
        public WarehouseController(DataContext db) => this.db = db;

        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Warehouse>>> GetAll()
        {
            try
            {
                var items = await db.Warehouses.Where(w => w.IsActive).OrderBy(o => o.Name).ToListAsync();

                if (items.Count == 0) return Ok(new List<Warehouse>());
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
        public async Task<ActionResult<List<Warehouse>>> GetDataById(int id)
        {
            try
            {
                var item = await db.Warehouses.Where(w => w.Id == id).SingleOrDefaultAsync();

                if (item == null) return Ok(new Warehouse());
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
        public async Task<ActionResult<Warehouse>> Save(Warehouse item)
        {
            try
            {
                var warehouse = new Warehouse()
                {
                    Name = item.Name,
                    Description = item.Description,
                    IsActive = true,
                    InputBy = item.InputBy,
                };
                db.Warehouses.Add(warehouse);
                await db.SaveChangesAsync();

                return Ok(warehouse);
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
        public async Task<ActionResult<Warehouse>> Update(Warehouse item)
        {
            try
            {
                var warehouse = await db.Warehouses.FindAsync(item.Id);
                if (warehouse == null) return BadRequest();
                warehouse.Name = item.Name;
                warehouse.Description = item.Description;                
                warehouse.ModifyDate = DateTime.Now;
                warehouse.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(warehouse);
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
        public async Task<ActionResult<Warehouse>> Remove(ActionVM item)
        {
            try
            {
                var warehouse = await db.Warehouses.FindAsync(item.Id);
                if (warehouse == null) return BadRequest();

                warehouse.IsActive = false;
                warehouse.ModifyDate = DateTime.Now;
                warehouse.ModifyBy = item.InputBy;

                await db.SaveChangesAsync();
                return Ok(warehouse);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
