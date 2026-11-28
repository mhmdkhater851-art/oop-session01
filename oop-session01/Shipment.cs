using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
    internal struct Shipment
    {
        private string? trackingCode;
        private string? description;
        private double weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        #region CTOR
        public Shipment(string? trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = default;
        }
        public Shipment(string? trackingCode, string? description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        } 
        #endregion

        #region Property
        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public string? TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }
        public string? Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }

            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }

            }
        }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }
        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee>0)
            {
                DeliveryFee = newFee;
               
            }
            
        }
        public void PrintShipment()
        {
            Console.WriteLine($"---Tracking Code: {TrackingCode} Description: {Description} Weight: {Weight} KG Delivery Fee: {DeliveryFee} EGP Destination: {Destination.GetFullAddress()} Estimated Cost: {EstimatedCost} EGP");
        }

        #endregion
    }

    
}
