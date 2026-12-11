

namespace AssimentOOP2
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry = "unknown";
        private decimal customsFee;

        public InternationalShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination,decimal customsFee, string destinationCountry)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee=customsFee;
        }

        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }
        public string DestinationCountry
        {
            get => destinationCountry;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;

            }

        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + CustomsFee; }
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee : {CustomsFee} EGP");
        }
    }
}
