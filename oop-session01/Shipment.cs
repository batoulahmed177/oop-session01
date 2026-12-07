using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Text;

namespace oop_session01
{
    public struct Shipment
    {

        private string TrackingCode;
        private string Description;
        private double Weight;
        private decimal DeliveryFee;
        public Shipment()
        {
            TrackingCode = trackingCode;
            Weight = 1;
            DeliveryFee = 50;
            Description = "Unknown";
            Destination = default;
        }
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
        }
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


        //3.Add the following methods to Shipment:
        //• UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
        //• PrintShipment(): prints all shipment information, including the estimated cost.
        public DeliveryAddress Destination { get; set; }




        public string trackingCode
        {
            get
            { return TrackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    TrackingCode = value;
                }
            }
        }

        public string description
        {
            get { return Description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    Description = value;

                }
                ;
            }
        }

        public double weight
        {
            get { return Weight; }
            set
            {
                if
                      (value > 0)
                {
                    Weight = value;
                }
                ;
            }

        }
        public decimal deliveryFee
        {
            get { return DeliveryFee; }
            private set
            {
                if
                      (value > 0)
                {
                    DeliveryFee = value;
                }
                 ;
            }

        }
        public double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + Weight * (double)5;
            }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;

            }
        }
        public void PrintShipment()
        {
            Console.WriteLine($"DeliveryFee {DeliveryFee} ,Weight {Weight},Description {Description} ,EstimatedCost {EstimatedCost},TrackingCode {TrackingCode}");
        }



    }
}

