
namespace AssimentOOP2
{
    internal class Shipment
    {
        string trackingCode;
        string description;
        decimal weight;
        decimal deliveryFee;
        public Shipment(string trackingcode)
        {
            //trackingcode = "Unknown";
            trackingCode = trackingcode;
            description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }
        public Shipment(string trackingCode, string description,
    decimal weight, decimal deliveryFee,
    DeliveryAddress destination) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }



        public DeliveryAddress Destination{get ; set ;}
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
           private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }
        public string Description
        {
             set 
            { if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
            get
            {
                return description;
            }
        }
        public decimal Weight
        {
            set
            {
                if (value > 0)
                    weight = value;
            }
            get { return weight; }
        }
        public decimal DeliveryFee
        {
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
            get { return deliveryFee; }
        }
        public virtual decimal EstimatedCost
        {
            get { return deliveryFee + Weight * 5; }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee=newFee ;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"TrackingCode :{TrackingCode}");
            Console.WriteLine($"Description :{Description}");
            Console.WriteLine($"Weight :{Weight} KG");
            Console.WriteLine($"DeliveryFee :{DeliveryFee} EGP");
            Console.WriteLine($"Destination :{Destination}");

            Console.WriteLine($"EstimatedCost :{EstimatedCost} EGP");


        }
    }
}
