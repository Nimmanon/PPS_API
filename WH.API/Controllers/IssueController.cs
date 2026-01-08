using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WH.API.Context;
using WH.API.Services;
using WH.Models;
using WH.Models.ViewModels;

namespace WH.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueController : ControllerBase
    {
        private readonly DataContext db;
        private StockService stockService = new StockService();
        public IssueController(DataContext db) => this.db = db;

        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Issue>>> GetAll()
        {
            try
            {
                var items = await db.Issues.Where(w => w.IsActive).OrderBy(o => o.WorkOrder).ToListAsync();

                if (items.Count == 0) return Ok(new List<Issue>());
                return Ok(items);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }



        [HttpGet("GetLocationByWorkOrder/{workOrder}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<int>>> GetLocationsByWorkOrder(int workOrder)
        {
            try
            {
                var item = await db.Stocks
                    .Where(r => r.WorkOrder == workOrder &&
            r.Year == DateTime.Now.Year &&
            r.Month == DateTime.Now.Month)


                     .Select(r => new
                     {
                         Id = r.Location.Id,
                         Name = r.Location.Name
                     })
                    .Distinct()
                    .ToListAsync();

                return Ok(item);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpGet("GetGroupByWorkOrder/{workOrder}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<int>>> GetGroupsByWorkOrder(int workOrder)
        {
            try
            {
                var item = await db.Stocks
                    .Where(r => r.WorkOrder == workOrder &&
            r.Year == DateTime.Now.Year &&
            r.Month == DateTime.Now.Month)

                     .Select(r => new
                     {
                         Id = r.Group.Id,
                         Name = r.Group.Name
                     })
                    .Distinct()
                    .ToListAsync();

                return Ok(item);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpGet("GetById/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Issue>>> GetDataById(int id)
        {
            try
            {
                var item = await db.Issues.Where(w => w.Id == id).SingleOrDefaultAsync();

                if (item == null) return Ok(new Issue());
                return Ok(item);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpGet("GetStatusByWorkOrder/{workOrder}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<object>> GetStatusByWorkOrder(int workOrder)
        {
            try
            {
                var status = await db.WoControls
                    .Where(r => r.Wo == workOrder && r.IsActive)
                    .Select(r => new
                    {
                        Id = r.Status.Id,
                        Name = r.Status.Name,
                        Remain = r.Qty - r.IssueQty
                    })
                    .Distinct()
                    .SingleOrDefaultAsync();

                if (status == null)
                    return NotFound();

                var stockList = await db.Stocks
                   .Where(x => x.Year == DateTime.Now.Year
                       && x.Month == DateTime.Now.Month
                       && x.WorkOrder == workOrder
                       && (x.BfQty + x.InQty) - x.OutQty > 0)
                   .ToListAsync();

                var stock = stockList.Select(s => new
                {
                    Location = s.Location,
                    Group = s.Group,
                    Remain = s.BfQty + s.InQty - s.OutQty,
                    Status = status
                }).ToList();

                return Ok(stock);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


      


        [HttpPost("Post")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<Issue>> Save(IssueVM item)
        {
            try

            {
                var location = await db.Locations.FindAsync(item.Location.Id);
                if (location == null) return BadRequest();

                //var area = await db.Areas.FindAsync(item.Area.Id);
                //if (area == null) return BadRequest();

                var group = await db.Groups.FindAsync(item.Group.Id);
                if (group == null) return BadRequest();

                var status = await db.Statuses.FindAsync(item.Status.Id);
                if (status == null) return BadRequest();

                //var unit = await db.Units.FindAsync(item.Unit.Id);
                //if (unit == null) return BadRequest();

                var Issue = new Issue()

                {
                    EmployeeCode = item.EmployeeCode,
                    WorkOrder = item.WorkOrder,
                    Location = location,
                    //Area = area,
                    Group = group,
                    Status = status,
                    //Unit = unit,
                    Qty = item.Qty,
                    IsActive = true,
                    InputBy = item.InputBy,
                };
                db.Issues.Add(Issue);


                //update wo controll
                if (item.Qty > 0)
                {
                    var wc = await db.WoControls.Where(x => x.IsActive && x.Wo == item.WorkOrder).FirstOrDefaultAsync();
                    if (wc != null)
                    {
                        wc.IssueQty += item.Qty;

                        wc.IsIssued = wc.Qty <= wc.IssueQty ? true : false;
                    }

                    await db.SaveChangesAsync();
                }

                //keep stock
                List<Models.Stock> stockList = new List<Models.Stock>();
                var date = DateTime.Now;
                stockService.addStockOut(date.Year, date.Month, location,  group, item.WorkOrder, item.Qty, stockList);

                //update stock
                StockController stock = new StockController(db);
                await stock.StockMove(stockList);
                await db.SaveChangesAsync();

                return Ok(Issue);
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
        public async Task<ActionResult<Issue>> Remove(ActionVM item)
        {
            try
            {
                var Issue = await db.Issues.FindAsync(item.Id);
                if (Issue == null) return BadRequest();
                Issue.IsActive = false;
                Issue.ModifyDate = DateTime.Now;
                Issue.ModifyBy = item.InputBy;
                await db.SaveChangesAsync();
                return Ok(Issue);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
