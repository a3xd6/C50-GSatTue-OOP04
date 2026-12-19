using C50_GSatTue_OOP04.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04.Classes
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment( string trackingCode,string description,decimal weight,decimal deliveryFee,DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
    }
}
