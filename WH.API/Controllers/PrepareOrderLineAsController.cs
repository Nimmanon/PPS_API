using Datacenter.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WH.API.Context;
using WH.Models.ViewModels;
using Emp.Models.TLP; // ✅ เพิ่มเพื่อเรียกใช้ TLP_ExpressExtensionContext

namespace WH.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrepareOrderLineAsController : ControllerBase
    {
        private readonly DataContext db;
        private readonly DbDataCenter2021Context dbc;
        private readonly TLP_ExpressExtensionContext empDb; // ✅ เพิ่ม context สำหรับ employee

        public PrepareOrderLineAsController(DataContext db, DbDataCenter2021Context dbc, TLP_ExpressExtensionContext empDb)
        {
            this.db = db;
            this.dbc = dbc;
            this.empDb = empDb;
        }

        [HttpGet("Get")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PcPrepareSupplyPrepareOrderLineAssVM>>> GetAll()
        {
            try
            {
                var currentYear = DateTime.Now.Year;
                var empMap = empDb.SetupEmpInformals
                    .ToDictionary(e => e.Empid, e => e.Name); // ✅ ทำ dictionary สำหรับค้นหาเร็ว

                var test = dbc.PcPrepareSupplyPrepareOrderLineAsses.Where(x=>x.ProductionOrderId == 700041).ToList();



                //เอาเฉพาะ workorder ปี ปัจจจุบัน
                var items = dbc.PcPrepareSupplyPrepareOrderLineAsses
    //.Where(x =>
    //    (x.PpReceiveDateTime.HasValue && x.PpReceiveDateTime.Value.Year == currentYear) ||
    //    (x.PpIssueDateTime.HasValue && x.PpIssueDateTime.Value.Year == currentYear)
    //)
    .OrderByDescending(x => x.PpReceiveDateTime ?? x.PpIssueDateTime ?? DateTime.MinValue)
    .Select(x => new PcPrepareSupplyPrepareOrderLineAssVM
    {
        ProductionOrderId = x.ProductionOrderId,
        ProductId = x.ProductId,
        ProductText = x.ProductText,
        PlanedQty = x.PlanedQty,
        PpIssueBy = x.PpIssueBy,
        PpIssueByName = x.PpIssueBy != null && empMap.ContainsKey(x.PpIssueBy) ? empMap[x.PpIssueBy] : "",
        PpReceiveByName = x.PpReceiveBy != null && empMap.ContainsKey(x.PpReceiveBy) ? empMap[x.PpReceiveBy] : "",
        PpIssueDateTime = x.PpIssueDateTime,
        PpReceiveBy = x.PpReceiveBy,
        PpReceiveDateTime = x.PpReceiveDateTime,
        OsPoStatus = x.OsPoStatus,
        PpReceiveToShelf = x.PpReceiveToShelf,

        PackingStatusID =
            (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? 1 :
            (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? 2 :
            (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? 3 : 0,

        PackingStatusName =
            (x.PpReceiveDateTime == null && x.PpIssueDateTime == null) ? "2.PC จ่ายออก" :
            (x.PpReceiveDateTime != null && x.PpIssueDateTime == null) ? "3.PP รับเข้าจุดเก็บ" :
            (x.PpReceiveDateTime != null && x.PpIssueDateTime != null) ? "4.PP จ่ายออก" :
            "ไม่มีสถานะ"
    })
    .Where(x=>x.ProductionOrderId==(long)700041)
    .ToList();

                return Ok(items);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}


