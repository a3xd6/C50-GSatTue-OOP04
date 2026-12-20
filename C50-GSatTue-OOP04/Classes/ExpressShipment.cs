using C50_GSatTue_OOP04.Interfaces;
using C50_GSatTue_OOP04.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04.Classes
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {

		#region Constructor

		public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,decimal extraFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
			ExtraFee = extraFee;
        }

		#endregion

		#region Properties

		private decimal extraFee;
		
		public decimal ExtraFee
        {
			get { return extraFee; }
			set 
			{
				if (value >= 0)
					extraFee = value;
			}
		}

		public override decimal EstimatedCost
		{
			get => DeliveryFee + (Weight * 5) + ExtraFee;
		}

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("===== Express Shipment =====");

            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");

            Console.WriteLine("================================");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }


        public decimal CalculateInsurance()
        {
            return 0.08m * EstimatedCost;
        }


        #endregion


    }
}
