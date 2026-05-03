using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Vicedo_IT201WM_LabExam2_Midterm
{
    internal class Variables
    {
        public Double amount_paid;
        public Double price;
        public Double total_price;
        public Double total_bill;
        public Double change;
        public Double discount_amt;
        public Double discounted_amt;

        public void ClearVariables()
        {
            amount_paid = 0;
            price = 0;
            total_bill = 0;
            change = 0;
            discount_amt = 0;
            discounted_amt = 0;
            total_price = 0;
        }
    }
}
