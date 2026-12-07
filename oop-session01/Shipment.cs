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
        public double EstimatedCost {
            get
            {
                return (double)DeliveryFee +Weight * (double)5;
                    }
        }
    }
    }

