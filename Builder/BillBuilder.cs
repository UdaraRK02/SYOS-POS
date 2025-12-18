using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Builder
{
    public class BillBuilder
    {
        private readonly BillDTO _bill;

        public BillBuilder()
        {
            _bill = new BillDTO
            {
                BillDate = DateTime.Now, // Default to the current date
                BillItems = new List<BillItemDTO>() // Initialize the list of items
            };
        }

        public BillBuilder SetCustomerID(int customerID)
        {
            _bill.CustomerID = customerID;
            return this;
        }

        public BillBuilder SetTransactionType(string transactionType)
        {
            _bill.TransactionType = transactionType;
            return this;
        }

        public BillBuilder AddBillItem(int itemID, string itemName, decimal itemPrice, int quantity)
        {
            var totalPrice = itemPrice * quantity;

            var billItem = new BillItemDTO
            {
                ItemID = itemID,
                Quantity = quantity,
                TotalPrice = totalPrice
            };

            _bill.BillItems.Add(billItem);
            _bill.TotalAmount += totalPrice;

            return this;
        }

        public BillBuilder ApplyDiscount(decimal discountAmount)
        {
            _bill.DiscountApplied = discountAmount;
            _bill.TotalAmount -= discountAmount;

            return this;
        }

        public BillBuilder SetCashTendered(decimal cashTendered)
        {
            _bill.CashTendered = cashTendered;
            _bill.ChangeReturned = cashTendered - _bill.TotalAmount;

            return this;
        }

        public BillDTO Build()
        {
            // Validate the final state of the bill if needed
            if (_bill.CustomerID <= 0)
            {
                throw new InvalidOperationException("CustomerID must be set.");
            }

            if (string.IsNullOrEmpty(_bill.TransactionType))
            {
                throw new InvalidOperationException("TransactionType must be set.");
            }

            if (_bill.BillItems.Count == 0)
            {
                throw new InvalidOperationException("Bill must have at least one item.");
            }

            if (_bill.TotalAmount < 0)
            {
                throw new InvalidOperationException("TotalAmount cannot be negative.");
            }

            return _bill;
        }
    }
}
