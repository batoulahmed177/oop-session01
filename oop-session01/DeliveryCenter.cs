using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session01
{
    internal struct DeliveryCenter
    {
        //        Add an integer indexer:
        //● Returns the shipment at the given position.
        //● Allows replacing a shipment.
        //● If the index is invalid, the getter returns default.
        //● If the index is invalid while setting, do noth
        private Shipment[] _shipments;
        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                { return _shipments[index]; }
                return default;
                ;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
                ;


            }

        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i].trackingCode== trackingCode)
                    {
                        return _shipments[i];
                    }
                }

                return default;
            }
        }

    }
}