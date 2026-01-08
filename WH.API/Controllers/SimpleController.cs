using Datacenter.Models;
using Emp.Models.TLP;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WH.API.Context;
using WH.Models;
using WH.Models.ViewModels;


namespace WH.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SimpleController : ControllerBase
    {
        private readonly DataContext db;
        private readonly DbDataCenter2021Context dbc;
        private readonly TLP_ExpressExtensionContext empDb;

        public SimpleController(DataContext db, DbDataCenter2021Context dbc, TLP_ExpressExtensionContext empDb)
        {
            this.db = db;
            this.dbc = dbc;
            this.empDb = empDb;
        }

        //[HttpGet("Get")]
        //public async Task<ActionResult<List<DumpdataSapProductionOrderHeader>>> GetAll()
        //{
        //    var currentYear = DateTime.Now.Year;
        //    var items = await dbc.DumpdataSapProductionOrderHeaders
        //        .AsNoTracking()
        //        .Where(x => x.DumpDateTime.Year == currentYear)
        //        //.Where(x => x.MainOrder)                 // << เฉพาะ true
        //        .OrderByDescending(x => x.ProductionOrderId)
        //        //.Take(100)
        //        .ToListAsync();
        //    return Ok(items);
        //}


        //[HttpGet("GetProductNameByWorkOrder/{workOrder}")]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<ActionResult<List<DumpdataSapProductionOrderHeader>>> GetPalnQtyByWorkOrder(int workOrder)
        //{
        //    try
        //    {
        //        var planqty = await dbc.DumpdataSapProductionOrderHeaders
        //     .AsNoTracking()
        //     .Where(x => x.ProductionOrderId == workOrder && x.MainOrder)             
        //     .Select(x => (decimal?)x.PlanedQty /* หรือ x.PlanedQty ถ้าชื่อจริงสะกดแบบนั้น */)
        //     .FirstOrDefaultAsync();

        //        if (planqty is null) return NotFound();   // ไม่มี WO นี้หรือค่าเป็น null
        //        return Ok(planqty);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.ToString());
        //    }
        //}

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


        //    [HttpGet("Get")]
        //    [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //    [ProducesResponseType(StatusCodes.Status404NotFound)]
        //    public async Task<ActionResult<List<PcPrepareSupplyPrepareOrderLineAssVM>>> GetAll()
        //    {
        //        try
        //        {
        //            var currentYear = DateTime.Now.Year;
        //            var empMap = empDb.SetupEmpInformals
        //                .ToDictionary(e => e.Empid, e => e.Name); // ✅ ทำ dictionary สำหรับค้นหาเร็ว

        //            //เอาเฉพาะ workorder ปี ปัจจจุบัน
        //            var items = dbc.PcPrepareSupplyPrepareOrderLineAsses
        //.Where(x =>
        //    (x.PpReceiveDateTime.HasValue && x.PpReceiveDateTime.Value.Year == currentYear) ||
        //    (x.PpIssueDateTime.HasValue && x.PpIssueDateTime.Value.Year == currentYear)
        //)
        //.OrderByDescending(x => x.PpReceiveDateTime ?? x.PpIssueDateTime ?? DateTime.MinValue)
        //.Select(x => new PcPrepareSupplyPrepareOrderLineAssVM
        //{
        //    ProductionOrderId = x.ProductionOrderId,
        //    ProductId = x.ProductId,
        //    ProductText = x.ProductText,
        //    PlanedQty = x.PlanedQty,
        //    PpIssueBy = x.PpIssueBy,
        //    PpIssueByName = x.PpIssueBy != null && empMap.ContainsKey(x.PpIssueBy) ? empMap[x.PpIssueBy] : "",
        //    PpReceiveByName = x.PpReceiveBy != null && empMap.ContainsKey(x.PpReceiveBy) ? empMap[x.PpReceiveBy] : "",
        //    PpIssueDateTime = x.PpIssueDateTime,
        //    PpReceiveBy = x.PpReceiveBy,
        //    PpReceiveDateTime = x.PpReceiveDateTime,
        //    OsPoStatus = x.OsPoStatus,
        //    PpReceiveToShelf = x.PpReceiveToShelf,

        //    PackingStatusID =
        //        (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? 1 :
        //        (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? 2 :
        //        (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? 3 : 0,

        //    PackingStatusName =
        //        (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? "2.PC จ่ายออก" :
        //        (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? "3.PP รับเข้าจุดเก็บ" :
        //        (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? "4.PP จ่ายออก" :
        //        "ไม่มีสถานะ"
        //})
        //.ToList();

        //            return Ok(items);
        //        }
        //        catch (Exception ex)
        //        {
        //            return BadRequest(ex.ToString());
        //        }
        //    }
        //[HttpGet("Get")]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<ActionResult<List<PcPrepareSupplyPrepareOrderLineAssVM>>> GetAll()
        //{
        //    try
        //    {
        //        var items = dbc.PcPrepareSupplyPrepareOrderLineAsses
        //      .Select(x => new PcPrepareSupplyPrepareOrderLineAssVM
        //      {
        //          ProductionOrderId = x.ProductionOrderId,
        //          // ...

        //          // เพิ่ม PackingStatusID และ PackingStatusName ตาม logic เดิม
        //          PackingStatusID =
        //              (x.PpReceiveDateTime == null && x.PpReceiveDateTime == null) ? 1 :
        //              (x.PpReceiveDateTime != null && x.PpReceiveDateTime == null) ? 2 :
        //              (x.PpReceiveDateTime != null && x.PpReceiveDateTime != null) ? 3 : 0,

        //          PackingStatusName =
        //              (x.PpIssueDateTime == null && x.PpIssueDateTime == null) ? "1.รอรับเข้า" :
        //              (x.PpIssueDateTime != null && x.PpIssueDateTime == null) ? "2.PC จ่ายออก" :
        //              (x.PpIssueDateTime != null && x.PpIssueDateTime != null) ? "3.PP รับเข้าจุดเก็บ" :
        //              (x.PpIssueDateTime != null && x.PcIssueDateTime != null) ? "4.PP จ่ายออก":
        //              "?"
        //      }).ToList();


        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.ToString());
        //    }
        //    }

        //[HttpGet("Get")]  //เรียงจากน้อยไปมาก
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<ActionResult<List<PcPrepareSupplyPrepareOrderLineAssVM>>> GetAll()
        //{
        //    try
        //    {
        //        var items = dbc.PcPrepareSupplyPrepareOrderLineAsses
        //            .Select(x => new PcPrepareSupplyPrepareOrderLineAssVM
        //            {
        //                ProductionOrderId = x.ProductionOrderId,
        //                ProductId = x.ProductId,
        //                ProductText = x.ProductText,
        //                PlanedQty = x.PlanedQty,
        //                PpIssueBy = x.PpIssueBy,
        //                PpIssueDateTime = x.PpIssueDateTime,
        //                PpReceiveBy = x.PpReceiveBy,
        //                PpReceiveDateTime = x.PpReceiveDateTime,
        //                OsPoStatus = x.OsPoStatus,

        //                // ✅ Logic เดิมจาก API เก่า
        //                PackingStatusID =
        //                    (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? 1 :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? 2 :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? 3 : 0,

        //                PackingStatusName =
        //                    (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? "2.PC จ่ายออก" :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? "3.PP รับเข้าจุดเก็บ" :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? "4.PP จ่ายออก" :
        //                    "ไม่มีสถานะ"
        //            })
        //            .ToList();

        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.ToString());
        //    }
        //}

        //ใช้ได้
        //[HttpGet("Get")]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<ActionResult<List<PcPrepareSupplyPrepareOrderLineAssVM>>> GetAll()
        //{
        //    try
        //    {
        //       // var emp = dbEmp.Setup_EmpInformals
        //       //.Select(e => new { e.EMPID, e.NAME })
        //       //.ToList();

        //        var items = dbc.PcPrepareSupplyPrepareOrderLineAsses
        //            .OrderByDescending(x => x.PpReceiveDateTime ?? x.PpIssueDateTime ?? DateTime.MinValue)
        //            .Select(x => new PcPrepareSupplyPrepareOrderLineAssVM
        //            {
        //                ProductionOrderId = x.ProductionOrderId,
        //                ProductId = x.ProductId,
        //                ProductText = x.ProductText,
        //                PlanedQty = x.PlanedQty,
        //                //PpIssueBy = emp.FirstOrDefault(e => e.EMPID == x.PpIssueBy)?.NAME,
        //                //PpIssueBy = x.PpIssueBy,
        //                PpIssueDateTime = x.PpIssueDateTime,
        //                PpReceiveBy = x.PpReceiveBy,
        //                PpReceiveDateTime = x.PpReceiveDateTime,
        //                OsPoStatus = x.OsPoStatus,
        //                PpReceiveToShelf = x.PpReceiveToShelf,

        //                // ✅ Logic เดิม
        //                PackingStatusID =
        //                    (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? 1 :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? 2 :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? 3 : 0,

        //                PackingStatusName =
        //                    (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? "2.PC จ่ายออก" :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? "3.PP รับเข้าจุดเก็บ" :
        //                    (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? "4.PP จ่ายออก" :
        //                    "ไม่มีสถานะ"
        //            })
        //            .ToList();

        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.ToString());
        //    }
        //}




    }

}
