using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.DTO
{
    public class BillItemDTO
    {
        public int BillItemID { get; set; }
        public int BillID { get; set; }
        public int ItemID { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
