using C50_GSatTue_OOP04.Interfaces;
using C50_GSatTue_OOP04.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04.Classes
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {


        #region Constructors

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal customsFee, string destinationCountry, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
			DestinationCountry = destinationCountry;
        }

        #endregion

        #region Properties

        private string destinationCountry="Unknown";

		public string DestinationCountry
        {
			get { return destinationCountry; }
			set 
			{
				if (!string.IsNullOrWhiteSpace(value))
					destinationCountry = value;
			}
		}

		private decimal customsFee;

		public decimal CustomsFee
        {
			get { return customsFee; }
			set 
			{
				if (value >= 0)
					customsFee = value;
			}
		}

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("===== International Shipment =====");

            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination Country: {destinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");

            Console.WriteLine("================================");
        }

        public virtual void GenerateCustomsReport()
        {
            
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }


        public decimal CalculateInsurance()
        {
            return 0.12m * EstimatedCost;
        }

        #endregion

    }
}
