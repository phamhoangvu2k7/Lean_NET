using System;
using System.Collections.Generic;
using System.Text;

namespace Strategy_Pattern
{
    internal class NoDiscountStrategy : IPromoteStrategy
    {
        public double DoDiscount(double price)
        {
            return price;
        }
    }
}
