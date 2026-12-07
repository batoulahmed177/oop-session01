using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public override string ToString()
        {
            return $"CITY:{City}, street: {Street}";
        }
    }
    public class Customer
    {
        public string Name;
        public override string ToString()
        {
            return $"NAME:{Name}";
        }
    }
}
