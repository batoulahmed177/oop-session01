using System.Runtime.InteropServices;

namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            //Part 01 : Theoretical Question1 Consider the following code:
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
            DeliveryAddress deliveryAddress = new DeliveryAddress() { City="cairo", Street="5 settlement" };

            DeliveryAddress dAddress = deliveryAddress;
            Console.WriteLine(dAddress);

            dAddress.City = "alex";
            dAddress.Street = "agamy";
            Console.WriteLine(deliveryAddress);

            Console.WriteLine( dAddress);
            //sol1 : it takes acopy of value so when i modify it i modify a copy of it not the original so deliveryAddress still has the same values
            Customer customer = new Customer() { Name = "batoul" };
            Customer customer2 = customer;
            Console.WriteLine(customer2);
            customer2.Name = "ali";
            Console.WriteLine(customer2);
            Console.WriteLine(customer);
            //sol2 : it takes the ref so when i modify it i have the ref it self and the 2 variables refer to the same location
            //so the updated  values both of them see it.l







            #endregion

        }
    }
}
