using Microsoft.VisualBasic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
            #region question3
            //            User Story: You are building a simple Smart Delivery Management System for a delivery company.The system
            //man - ages shipment data, delivery addresses, prices, and shipment searching.Build it as a Console Application that
            //reads data from the user and prints shipment information.
            //What you need to build :
            //1.Create a DeliveryAddress struct with :
            //• City of type string.
            //• Street of type string.
            //• BuildingNumber of type int.
            //• A constructor that initializes all fields.
            //• A GetFullAddress() method that returns the complete address as one string.
            //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
            //the original didnot change.
            DeliveryAddress deliveryAddress1 = new DeliveryAddress("cairo ", "masr elgdida", 155);
            deliveryAddress1.GetFullAddress();
            DeliveryAddress deliveryAddress2 =deliveryAddress1;
            deliveryAddress2.BuildingNumber = 22;
            deliveryAddress2.City = "paris";
            deliveryAddress2.Street = "le beau";
            deliveryAddress1.GetFullAddress();
            deliveryAddress2.GetFullAddress();



            #endregion
            #region question3
            //            2.Ceate a Shipment struct
            //The struct should contain the following private fields:
            //● TrackingCode
            //● Description
            //● Weight
            //● DeliveryFee
            //It should also contain a public property:
            //● Destination(DeliveryAddress)
            //Apply proper encapsulation using public properties with the following validation rules:
            //● TrackingCode cannot be null, empty, or whitespace.
            //● Description cannot be null, empty, or whitespace.
            //● Weight must be greater than 0.
            //● DeliveryFee must be greater than 0.
            //● If an invalid value is assigned, keep the previous valid value.
            //Add the following properties:
            //● TrackingCode: read-only from outside the struct.
            //● Description: read/write property with validation.
            //● Weight: read/write property with validation.
            //● DeliveryFee: public getter and private setter.
            //● Destination: public read/write property.
            //● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5)
            //The EstimatedCost value must be calculated when requested and must not be stored in a separate field
            Shipment shipment = new Shipment()
            {
                weight = 100.4,
                description = "laptop",

            };
            shipment.Destination = deliveryAddress1;
          Console.WriteLine(shipment.Destination);
            shipment.description="laptop";

            Console.WriteLine(  shipment.EstimatedCost);



            #endregion
            #region question4
            //            2.Add constructor overloading to Shipment:
            //• The first constructor receives only trackingCode.
            //• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
            //default destination.
            //• The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
            //• Each constructor must initialize the object with valid data.
            //3.Add the following methods to Shipment:
            //• UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
            //• PrintShipment(): prints all shipment information, including the estimated cost.
            Shipment shipment2 = new Shipment("23457b","computer",139.5,45,deliveryAddress1);
            Console.WriteLine( shipment2.weight);
            Console.WriteLine(shipment2.Destination);
            shipment2.PrintShipment
                ();
            shipment2.UpdateDeliveryFee
                (80);
            shipment2.PrintShipment
                ();
            #endregion
            #region question5
            //            5.Create a DeliveryCenter struct
            //Note : For this assignment, implement DeliveryCenter as a struct. In the next assignment, after
            //learning Classes and Inheritance, you will refactor it into a class.
            //The DeliveryCenter struct should store up to 10 shipments using a private Shipment[] array.
            //Add an integer indexer:
            //● Returns the shipment at the given position.
            //● Allows replacing a shipment.
            //● If the index is invalid, the getter returns default.
            //● If the index is invalid while setting, do nothing.
            //Add a string indexer:
            //● Returns the first shipment with the matching tracking code.
            //● Returns default if no matching shipment is found.
            //Add Method named AddShipment:
            //● Adds the shipment to the first available position.
            //● Returns true if the shipment was added successfully.
            //● Returns false if the delivery center is ful1
            DeliveryCenter deli = new DeliveryCenter();
            Shipment s = deli[2];
            #endregion
            #region question6
            //            6.In Main, build a Console Application that does the following:
            //a) a.Create a DeliveryCenter.
            //b) b.Read data for three shipments from the user.
            //c) c.Create each Shipment and add it to the DeliveryCenter.
            //d) d.Print the three shipments using the integer indexer.
            //e) e.Ask the user to enter a tracking code.
            //f) f.Search for the shipment using the string indexer.
            //g) g.Print the shipment if found; otherwise print:Shipment not found.
            //h) Demonstrate the DeliveryAddress struct copy behavior
            DeliveryCenter dc = new DeliveryCenter();

            #endregion

    }
    } }