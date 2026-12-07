using System.Runtime.InteropServices;

namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //Part 01 : Theoretical Question1 Consider the following code:
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
            DeliveryAddress deliveryAddress = new DeliveryAddress() { City = "cairo", Street = "5 settlement" };

            DeliveryAddress dAddress = deliveryAddress;
            Console.WriteLine(dAddress);

            dAddress.City = "alex";
            dAddress.Street = "agamy";
            Console.WriteLine(deliveryAddress);

            Console.WriteLine(dAddress);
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
            #region question2
            //a) Identify at least three problems with this design from an encapsulation perspective.
            // b) How can private fields and public properties improve this design?

            //sol1:
            //any one can access easily to data there is no encapsulation it isn't private   1
            //the struct it self is public i can access anywhere not just inside the same project 2
//no validation
//sol2 private fields there is no one can access the fields outside the class they can access it through properities
//and through public properties i can validate the values

            #endregion
        }
    } }