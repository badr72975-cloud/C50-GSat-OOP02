namespace AssimentOOP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //1-a) What is the difference between a class and a struct?
            //simply class refrence type , struct value type
            //class stored at stack and heap , struct stored at stack only
            //class support inheritance ,struct not
            //if i create a class and create object from it and equel it as 
            //another object and change in obgect 2 and print all data in objects print the same data
            //struct data was changed

            //b) Why are classes more suitable than structs for large applications?
            //because it supports inheritance and load a big data 
            #endregion
            #region Question2
            //a) Which class is the parent class  => shipment
            //b) Which class is the child class? => Express shipment
            //c) What members are inherited by ExpressShipment? => field ,property method if was not private
            //d) Why is inheritance better than duplicating the same code in multiple classes? =>less line of code,maintainabillty
            #endregion
            #region part02

           
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);


            
            Console.WriteLine("\nEnter Standard Shipment Data:");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight;
            while (!decimal.TryParse(Console.ReadLine(), out weight) || weight <= 0)
            {
                Console.Write("Enter a valid Weight greater than 0: ");
            }

            Console.Write("Delivery Fee: ");
            decimal deliveryFee;
            while (!decimal.TryParse(Console.ReadLine(), out deliveryFee) || deliveryFee <= 0)
            {
                Console.Write("Enter a valid Delivery Fee greater than 0: ");
            }

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int buildingNumber;
            while (!int.TryParse(Console.ReadLine(), out buildingNumber) || buildingNumber <= 0)
            {
                Console.Write("Enter a valid Building Number: ");
            }

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

            StandardShipment standard = new StandardShipment(
                trackingCode, description, weight, deliveryFee, address);

            Console.WriteLine("\nEnter Express Shipment Data:");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal expressWeight;
            while (!decimal.TryParse(Console.ReadLine(), out expressWeight) || expressWeight <= 0)
            {
                Console.Write("Enter a valid Weight greater than 0: ");
            }

            Console.Write("Delivery Fee: ");
            decimal expressDeliveryFee;
            while (!decimal.TryParse(Console.ReadLine(), out expressDeliveryFee) || expressDeliveryFee <= 0)
            {
                Console.Write("Enter a valid Delivery Fee greater than 0: ");
            }

            Console.Write("City: ");
            string expressCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int expressBuildingNumber;
            while (!int.TryParse(Console.ReadLine(), out expressBuildingNumber) || expressBuildingNumber <= 0)
            {
                Console.Write("Enter a valid Building Number: ");
            }

            DeliveryAddress expressAddress = new DeliveryAddress(
                expressCity, expressStreet, expressBuildingNumber);

            Console.Write("Extra Fee: ");
            decimal extraFee;
            while (!decimal.TryParse(Console.ReadLine(), out extraFee) || extraFee < 0)
            {
                Console.Write("Enter a valid Extra Fee (0 or greater): ");
            }

            ExpressShipment express = new ExpressShipment(
                expressTrackingCode,
                expressDescription,
                expressWeight,
                expressDeliveryFee,
                expressAddress,
                extraFee);

            // ---------- International Shipment ----------
            Console.WriteLine("\nEnter International Shipment Data:");

            Console.Write("Tracking Code: ");
            string intlTrackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string intlDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal intlWeight;
            while (!decimal.TryParse(Console.ReadLine(), out intlWeight) || intlWeight <= 0)
            {
                Console.Write("Enter a valid Weight greater than 0: ");
            }

            Console.Write("Delivery Fee: ");
            decimal intlDeliveryFee;
            while (!decimal.TryParse(Console.ReadLine(), out intlDeliveryFee) || intlDeliveryFee <= 0)
            {
                Console.Write("Enter a valid Delivery Fee greater than 0: ");
            }

            Console.Write("City: ");
            string intlCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string intlStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int intlBuildingNumber;
            while (!int.TryParse(Console.ReadLine(), out intlBuildingNumber) || intlBuildingNumber <= 0)
            {
                Console.Write("Enter a valid Building Number: ");
            }

            DeliveryAddress intlAddress = new DeliveryAddress(
                intlCity, intlStreet, intlBuildingNumber);

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee;
            while (!decimal.TryParse(Console.ReadLine(), out customsFee) || customsFee < 0)
            {
                Console.Write("Enter a valid Customs Fee (0 or greater): ");
            }

            InternationalShipment international = new InternationalShipment(
                intlTrackingCode,
                intlDescription,
                intlWeight,
                intlDeliveryFee,
                intlAddress,
                customsFee,
                country);

            Console.WriteLine();

            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full.");

            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full.");

            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full.");

            Console.WriteLine("\n========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("========================================");
            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment? found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine("Shipment Found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");
            center.PrintAllShipments();



            #endregion


        }







    }


}
    

