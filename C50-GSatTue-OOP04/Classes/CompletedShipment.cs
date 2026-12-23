using C50_GSatTue_OOP04.Interfaces;
using C50_GSatTue_OOP04.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04.Classes
{
    internal sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment( string trackingCode,string description,decimal weight,decimal deliveryFee,DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override decimal EstimatedCost => throw new NotImplementedException();
        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }

        public decimal CalculateInsurance()
        {
            throw new NotImplementedException();
        }

        public string GetTrackingStatus()
        {
            throw new NotImplementedException();
        }
    }

}
