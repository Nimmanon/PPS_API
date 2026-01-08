using Datacenter.Models;
using Emp.Models.TLP;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WH.API.Context;
using WH.API.Services;
using WH.Models;
using WH.Models.ViewModels;

namespace WH.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiveController : ControllerBase
    {
        private readonly DataContext db;
        private readonly DbDataCenter2021Context dbc;
        private StockService stockService = new StockService();
        private readonly TLP_ExpressExtensionContext empDb;

        public ReceiveController(DataContext db, DbDataCenter2021Context dbc) { this.db = db; this.dbc = dbc; }



        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Receive>>> GetAll()
        {
            try
            {
                var items = await db.Receives.Where(w => w.IsActive).OrderBy(o => o.WorkOrder).ToListAsync();
                //var items=dbc.DumpdataSapProductDatas.ToList();//ดึงข้อมูลจาก DbDataCenter2021Context

                if (items.Count == 0) return Ok(new List<Receive>());
                return Ok(items);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpGet("GetLastLocationByWo/{workOrder}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Receive>>> GetLastLocationByWo(int workOrder)
        {
            try
            {
                var items = await db.Receives.Where(w => w.WorkOrder== workOrder ).OrderByDescending(o => o.InputDate).FirstAsync();
                //var items=dbc.DumpdataSapProductDatas.ToList();//ดึงข้อมูลจาก DbDataCenter2021Context

                if (items == null) return Ok(null);
                return Ok(items);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        private ReceiveResponse GetDataResponse(WoControll item)
        {
            var now = DateTime.Now.Date;
            var receive = db.Receives
                              .FirstOrDefault(r => r.IsActive && r.WorkOrder == item.Wo);

            var receivedate = receive != null ? receive.InputDate.Date : item.InputDate.Date;

            var product = (dbc.DumpdataSapProductionOrderHeaders.AsNoTracking()
                   .Where(x => x.MainOrder && x.ProductionOrderId==item.Wo)
                   .FirstOrDefault())?.ProductText ?? "";

            var result = new ReceiveResponse()
            {
                WorkOrder = item.Wo,
                StatusId = item.Status.Id,
                StatusName = item.Status.Name,
                Aging = (now - receivedate.Date).Days,
                IsCheck = item.Status.Value != null && item.Status.Value.ToLower() != "complete",
                Product = product,
            };
            return result;
        }

        [HttpGet("GetGrouped")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GroupedReceiveDto>>> GetGrouped()
        {
            try
            {
                var now = DateTime.Now; // หรือ DateTime.UtcNow

                var baseList = await db.WoControls.AsNoTracking()
                         .Where(w => w.IsActive && w.IsIssued == false /*&& w.Wo == 706034*/)
                         //.Where(w => w.IsActive && w.IsIssued == false)
                         .Select(w => new ReceiveResponse
                         {
                             WorkOrder = w.Wo,
                             StatusId = w.Status.Id,
                             StatusName = w.Status.Name,
                             Aging = EF.Functions.DateDiffDay(
                                         db.Receives
                                           .Where(r => r.IsActive && r.WorkOrder == w.Wo)
                                           .Select(r => (DateTime?)r.InputDate)
                                           .Min() ?? w.InputDate,
                                         now),
                             IsCheck = w.Status.Value != null && w.Status.Value.ToLower() != "complete",
                             Product = null // เติมทีหลัง
                         })
                         .ToListAsync();

                var woIds = baseList.Select(x => x.WorkOrder).Distinct().ToList();

                var prodMap = (await dbc.DumpdataSapProductionOrderHeaders.AsNoTracking()
                    .Where(x => x.MainOrder /*&& woIds.Contains((int)x.ProductionOrderId)*/)
                    .Select(x => new { Wo = (int)x.ProductionOrderId, x.ProductText })
                    .ToListAsync())
                    .ToDictionary(x => x.Wo, x => x.ProductText);

                foreach (var it in baseList)
                    it.Product = prodMap.TryGetValue(it.WorkOrder, out var p) ? p : null;


                return Ok(baseList);


            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }





        [HttpPost("Complete")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GroupedReceiveDto>>> Complete(List<int> items)
        {
            try
            {

                var woList = new List<WoControll>();
                foreach (var wo in items)
                {
                    var control = await db.WoControls.Where(x => x.Wo == wo && x.IsActive == true).FirstOrDefaultAsync();
                    if (control != null)
                    {
                        control.IsActive = false;
                        control.ModifyDate = DateTime.Now;
                    }

                    var status = await db.Statuses.Where(x => x.Value.ToLower() == "complete").FirstOrDefaultAsync();
                    var woc = new WoControll
                    {
                        Wo = wo,
                        Status = status,
                        InputDate = DateTime.Now,
                        Qty = control?.Qty ?? 0
                    };

                    db.WoControls.Add(woc);
                    woList.Add(woc);
                }
                await db.SaveChangesAsync();


                var result = new List<ReceiveResponse>();
                foreach(var wc in woList)
                {
                    result.Add(GetDataResponse(wc));
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpPost("Success")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GroupedReceiveDto>>> UpdateStatus(List<int> items)
        {
            try
            {

                var woList = new List<WoControll>();
                foreach (var wo in items)
                {
                    var control = await db.WoControls.Where(x => x.Wo == wo && x.IsActive == true).FirstOrDefaultAsync();
                    if (control != null)
                    {
                        control.IsActive = false;
                        control.ModifyDate = DateTime.Now;
                    }

                    var status = await db.Statuses.Where(x => x.Value.ToLower() == "success").FirstOrDefaultAsync();
                    var woc = new WoControll
                    {
                        Wo = wo,
                        Status = status,
                        InputDate = DateTime.Now,
                        Qty = control?.Qty ?? 0
                    };

                    db.WoControls.Add(woc);
                    woList.Add(woc);
                }
                await db.SaveChangesAsync();


                var result = new List<ReceiveResponse>();
                foreach (var wc in woList)
                {
                    result.Add(GetDataResponse(wc));
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        [HttpGet("GetDatacenter")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Receive>>> GetAllDatacenter()
        {
            try
            {
                //var items = await db.Receives.Where(w => w.IsActive).OrderBy(o => o.WorkOrder).ToListAsync();
                var items = dbc.DumpdataSapProductDatas.ToList();//ดึงข้อมูลจาก DbDataCenter2021Context

                if (items.Count == 0) return Ok(new List<Receive>());
                return Ok(items);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        //อันนี้คืออันที่ใช้ได้
        [HttpGet("GetStatusByWorkOrder/{workOrder}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<StatusVM>>> GetStatusByWorkOrder(int workOrder)
        {
            try
            {
                var status = await dbc.PcPrepareSupplyPrepareOrderLineAsses
                                    .Where(x => x.ProductionOrderId == workOrder)
                                    .OrderByDescending(x => x.PpReceiveDateTime ?? x.PpIssueDateTime ?? DateTime.MinValue)
                                    .Select(x => new StatusVM
                                    {
                                        PackingStatusID =
                                            (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? 1 :
                                            (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? 2 :
                                            (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? 3 : 0,

                                        PackingStatusName =
                                                            (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? "2.PC จ่ายออก" :
                                                            (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? "3.PP รับเข้าจุดเก็บ" :
                                                            (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? "4.PP จ่ายออก" :
                                                            "ไม่มีสถานะ",
                                        PlanQty = x.PlanedQty,
                                        PpReceiveToShelf = x.PpReceiveToShelf
                                    })
                                    .FirstOrDefaultAsync(); // ← เอาแค่ตัวล่าสุด

                return Ok(status);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("GetPalnQtyByWorkOrder/{workOrder}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<DumpdataSapProductionOrderHeader>>> GetPalnQtyByWorkOrder(int workOrder)
        {
            try
            {
                var planqty = await dbc.DumpdataSapProductionOrderHeaders
             .AsNoTracking()
             .Where(x => x.ProductionOrderId == workOrder && x.MainOrder)
             .Select(x => (decimal?)x.PlanedQty /* หรือ x.PlanedQty ถ้าชื่อจริงสะกดแบบนั้น */)
             .FirstOrDefaultAsync();

                if (planqty is null) return NotFound();   // ไม่มี WO นี้หรือค่าเป็น null

                var receivedqty = db.WoControls.FirstOrDefault(x => x.IsActive && x.Wo==workOrder)?.Qty ?? 0;

                var result = new
                {
                    PlanQty = planqty,
                    ReceivedQty = receivedqty
                };
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("GetProductTextByWorkOrder/{workOrder}")]
        public async Task<ActionResult<string>> GetProductTextByWorkOrder(int workOrder)
        {
            try
            {
                var productText = await dbc.DumpdataSapProductionOrderHeaders
                    .AsNoTracking()
                    .Where(x => x.ProductionOrderId == workOrder && x.MainOrder)
                    .Select(x => x.ProductText)
                    .FirstOrDefaultAsync();

                if (productText == null)
                    return NotFound(); // ไม่มี WorkOrder นี้ หรือ ProductText เป็น null

                return Ok(productText);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }


        [HttpGet("GetById/{workOder}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Receive>>> GetDataById(int workOder)
        {
            try
            {
                var item = await db.Receives.Where(w => w.WorkOrder == workOder).ToListAsync();

                if (item == null) return Ok(new Receive());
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
        public async Task<ActionResult<Receive>> Save(ReceiveVM item)
        {
            try
            {

                var location = await db.Locations.FindAsync(item.Location.Id);
                if (location == null) return BadRequest();

                // var area = await db.Areas.FindAsync(item.Area.Id);
                //if (area == null) return BadRequest();

                var group = await db.Groups.FindAsync(item.Group.Id);
                if (group == null) return BadRequest();

                var status = await db.Statuses.FindAsync(item.Status.Id);
                if (status == null) return BadRequest();

                var Receive = new Receive()

                {
                    EmployeeCode = item.EmployeeCode,
                    WorkOrder = item.WorkOrder,
                    Location = location,
                    Group = group,
                    Status = status,
                    Qty = item.Qty,
                    IsActive = true,
                    InputBy = item.InputBy,
                };
                db.Receives.Add(Receive);

                //check existingWo
                var wo = await db.WoControls
                .Where(w => w.IsActive && w.Wo == item.WorkOrder)
                .SingleOrDefaultAsync();

                bool isStatusChanged = wo?.Status.Id != status.Id;

                var result = new ReceiveResponse();
                if (wo == null || isStatusChanged)
                {
                    if (wo != null)
                        wo.IsActive = false;

                    var newWo = new WoControll
                    {
                        Wo = item.WorkOrder,
                        Status = status,
                        InputDate = DateTime.Now,
                        Qty = (wo?.Qty ?? 0) + item.Qty
                    };

                    db.WoControls.Add(newWo);
                    result = GetDataResponse(newWo);
                }
                else
                {
                    
                    wo.Qty += item.Qty;
                    wo.IsIssued = wo.Qty == wo.IssueQty ? true : false;
                    result = GetDataResponse(wo);
                }

                //keep stock
                List<Models.Stock> stockList = new List<Models.Stock>();
                var date = DateTime.Now;
                stockService.addStockIn(date.Year, date.Month, location, group, item.WorkOrder, item.Qty, stockList);
                //update stock
                StockController stock = new StockController(db);
                await stock.StockMove(stockList);
                await db.SaveChangesAsync();                
                
                return Ok(result);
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
        public async Task<ActionResult<Receive>> Remove(ActionVM item)
        {
            try
            {
                var Receive = await db.Receives.FindAsync(item.Id);
                if (Receive == null) return BadRequest();
                Receive.IsActive = false;
                Receive.ModifyDate = DateTime.Now;
                Receive.ModifyBy = item.InputBy;
                await db.SaveChangesAsync();
                return Ok(Receive);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
