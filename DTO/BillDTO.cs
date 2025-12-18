using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.DTO
{
    public class BillDTO
    {
        public int BillID { get; set; }
        public int CustomerID { get; set; }
        public DateTime BillDate { get; set; }
        public string TransactionType { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? CashTendered { get; set; }
        public decimal? ChangeReturned { get; set; }
        public decimal? DiscountApplied { get; set; }
        public List<BillItemDTO> BillItems { get; set; } = new List<BillItemDTO>();
    }
}
