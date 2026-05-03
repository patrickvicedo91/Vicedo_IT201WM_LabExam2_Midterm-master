using System;
using System.Collections.Generic;
using System.Text;

namespace Vicedo_IT201WM_LabExam2_Midterm
{
    internal class Price_Item_Value
    {
        public String price, itemname, discount_amount;

        public void SetPriceItemValue(string item_name, string item_price)
        {
            this.itemname = item_name;
            this.price = item_price;
        }

        public void SetPriceDiscountAmountValue(string discount_amt, string priceItem)
        {
            this.price = priceItem;
            this.discount_amount = discount_amt;
        }

        public String GetItemName()
        {
            return itemname;
        }

        public String GetPrice()
        {
            return price;
        }

        public String GetDiscountAmount()
        {
            return discount_amount;
        }
    }
}
