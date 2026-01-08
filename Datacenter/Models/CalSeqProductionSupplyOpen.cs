using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class CalSeqProductionSupplyOpen
{
    public long Id { get; set; }

    public long CalSeqProductionHeaderId { get; set; }

    public long DocId { get; set; }

    public string InputMaterialId { get; set; } = null!;

    public decimal Open { get; set; }

    public decimal BomRegularStockLevel1Onhand { get; set; }

    public decimal BomRegularStockLevel1UsedBefore { get; set; }

    public decimal BomRegularStockLevel1Balance { get; set; }

    public decimal BomRegularStockLevel1Use { get; set; }

    public decimal BomRegularStockLevel1Remain { get; set; }

    public decimal BomRegularStockLevel2Onhand { get; set; }

    public decimal BomRegularStockLevel2UsedBefore { get; set; }

    public decimal BomRegularStockLevel2Balance { get; set; }

    public decimal BomRegularStockLevel2Use { get; set; }

    public decimal BomRegularStockLevel2Remain { get; set; }

    public bool BomRegularCase1 { get; set; }

    public bool BomRegularCase2 { get; set; }

    public string BomChangeInputMaterialId { get; set; } = null!;

    public decimal BomChangeStockLevel1Onhand { get; set; }

    public decimal BomChangeStockLevel1UsedBefore { get; set; }

    public decimal BomChangeStockLevel1Balance { get; set; }

    public decimal BomChangeStockLevel1Use { get; set; }

    public decimal BomChangeStockLevel1Remain { get; set; }

    public decimal BomChangeStockLevel2Onhand { get; set; }

    public decimal BomChangeStockLevel2UsedBefore { get; set; }

    public decimal BomChangeStockLevel2Balance { get; set; }

    public decimal BomChangeStockLevel2Use { get; set; }

    public decimal BomChangeStockLevel2Remain { get; set; }

    public bool BomChangeCase1 { get; set; }

    public bool BomChangeCase2 { get; set; }

    public bool Case3 { get; set; }

    public int CalSequence { get; set; }

    public decimal NotEnough { get; set; }

    public virtual CalSeqProductionHeader CalSeqProductionHeader { get; set; } = null!;
}
