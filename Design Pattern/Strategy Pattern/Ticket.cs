using System;
using System.Collections.Generic;
using System.Text;

namespace Strategy_Pattern
{
    internal class Ticket
    {
        private IPromoteStrategy _promoteStrategy;
        private string _name;
        private double _price;

        public string Getname()
        {
            return _name;
        }

        public void Setname(string value)
        {
            _name = value;
        }

        public double GetPrice()
        {
            return _price;
        }

        public void SetPrice(double value)
        {
            _price = value;
        }

        public IPromoteStrategy GetPromoteStrategy()
        {
            return _promoteStrategy;
        }

        public void SetPromoteStrategy(IPromoteStrategy promoteStrategy)
        {
            _promoteStrategy = promoteStrategy;
        }

        public Ticket()
        {

        }

        public Ticket(IPromoteStrategy promoteStrategy)
        {
            _promoteStrategy = promoteStrategy;
        }

        public double GetPromotePrice()
        {
            return _promoteStrategy.DoDiscount(_price);
        }
    }
}
