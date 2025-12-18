using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.DTO
{
    public class OnlineStoreInventoryDTO
    {
        public int InventoryID { get; set; }
        public int ItemID { get; set; }
        public int StockID { get; set; }
        public int QuantityAvailable { get; set; }
    }
}
