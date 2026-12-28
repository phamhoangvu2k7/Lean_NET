using System;
using System.Collections.Generic;
using System.Text;

namespace Strategy_Pattern
{
    internal class QuaterDiscountStrategy : IPromoteStrategy
    {
        public double DoDiscount(double price)
        {
            return price * 0.75;
        }
    }
}
