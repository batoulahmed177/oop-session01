using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;
        public DeliveryAddress( string city, string street, int buildingnum)
        {
            City = city;
            Street= street;
            BuildingNumber = buildingnum;
        }
        public void GetFullAddress() {

            Console.WriteLine($"city  :{City} street:  {Street}   buldingNum:  {BuildingNumber}");
        }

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
