using System;
using System.Text;

namespace SmartDeliveryManagementSystemOOP02
{
    /* =========================================================================
     * OOP 02 - PART 01: THEORETICAL QUESTIONS
     * =========================================================================
     * Question 1:
     * a) Difference between class and struct:
     *    - Class is a Reference Type (stored on the managed heap; variables hold
     *      references to the object). Struct is a Value Type (stored inline /
     *      on the stack; copying copies the actual data).
     *    - Classes support full inheritance and parameterless constructors/destructors;
     *      structs cannot inherit from another class/struct (only implement interfaces).
     *    - Classes can be null; structs are non-nullable value types by default.
     *
     * b) Why classes are more suitable for large applications:
     *    - Copying large structs repeatedly incurs higher memory/copy overhead.
     *    - Large domain models usually have complex state, identity, and inheritance
     *      hierarchies, which reference types and polymorphism handle naturally.
     *
     * Question 2:
     * a) Parent (base) class: Shipment
     * b) Child (derived) class: ExpressShipment
     * c) Inherited members: TrackingCode property (plus inherited System.Object
     *    members like ToString(), Equals(), GetHashCode(), GetType()).
     * d) Why inheritance is better than duplicating code:
     *    - Promotes code reuse, reduces maintenance burden and bugs when shared
     *      logic changes, and enables polymorphism.
     * ========================================================================= */

    // Value Object struct kept as struct
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = string.IsNullOrWhiteSpace(city) ? "Unknown" : city.Trim();
            Street = string.IsNullOrWhiteSpace(street) ? "Unknown" : street.Trim();
            BuildingNumber = buildingNumber > 0 ? buildingNumber : 1;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // 1. Shipment Base Class
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value.Trim();
                }
                else if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    trackingCode = "N/A";
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value.Trim();
                }
            }
        }

        public decimal Weight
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

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m); }
        }

        // Constructor 1: only trackingCode with defaults
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Cairo", "Default Street", 1))
        {
        }

        // Constructor 2: full initialization with validation
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode.Trim() : "N/A";
            this.description = !string.IsNullOrWhiteSpace(description) ? description.Trim() : "Unknown";
            this.weight = weight > 0 ? weight : 1m;
            this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // 2a. StandardShipment
    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }

    // 2b. ExpressShipment
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m) + ExtraFee; }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.extraFee = extraFee >= 0 ? extraFee : 0m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // 2c. InternationalShipment
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value.Trim();
                }
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m) + CustomsFee; }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.destinationCountry = !string.IsNullOrWhiteSpace(destinationCountry)
                ? destinationCountry.Trim()
                : "International";
            this.customsFee = customsFee >= 0 ? customsFee : 0m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }
    }

    // 3. DeliveryCenter Class (up to 20 shipments)
    public class DeliveryCenter
    {
        private readonly Shipment[] shipments;
        private int count;

        public string CenterName { get; set; }
        public int Count => count;

        public DeliveryCenter(string centerName = "Main Center")
        {
            CenterName = !string.IsNullOrWhiteSpace(centerName) ? centerName.Trim() : "Main Center";
            shipments = new Shipment[20];
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                {
                    return null;
                }
                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < count && value != null)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return null;
                }

                for (int i = 0; i < count; i++)
                {
                    if (shipments[i] != null &&
                        string.Equals(shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                if (shipments[i] != null &&
                    string.Equals(shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==========================================");
            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 1 & 2. Create DeliveryCenter and read center name
            DeliveryCenter center = new DeliveryCenter();
            Console.Write("Enter Delivery Center Name: ");
            center.CenterName = Console.ReadLine() ?? "Cairo Center";
            Console.WriteLine();

            // 3 to 7. Read Standard, Express, and International shipments
            Console.WriteLine("--- Enter Standard Shipment Data ---");
            StandardShipment stdShipment = ReadStandardShipment();
            if (center.AddShipment(stdShipment))
                Console.WriteLine("Shipment Added Successfully.\n");

            Console.WriteLine("--- Enter Express Shipment Data ---");
            ExpressShipment expShipment = ReadExpressShipment();
            if (center.AddShipment(expShipment))
                Console.WriteLine("Shipment Added Successfully.\n");

            Console.WriteLine("--- Enter International Shipment Data ---");
            InternationalShipment intlShipment = ReadInternationalShipment();
            if (center.AddShipment(intlShipment))
                Console.WriteLine("Shipment Added Successfully.\n");

            // 8. Print all shipments
            center.PrintAllShipments();

            // 9. Search using string indexer
            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine($"Shipment Found: {found.TrackingCode} - {found.Description} (Estimated Cost: {found.EstimatedCost} EGP)\n");
            }
            else
            {
                Console.WriteLine("Shipment not found.\n");
            }

            // 10 & 11. Remove a shipment and print remaining shipments
            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";
            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.\n");
            }
            else
            {
                Console.WriteLine("Shipment not found to remove.\n");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            for (int i = 0; i < center.Count; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
        }

        private static (string code, string desc, decimal weight, decimal fee, DeliveryAddress address) ReadBaseShipmentFields()
        {
            Console.Write("Tracking Code: ");
            string code = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string desc = Console.ReadLine() ?? "";

            Console.Write("Weight (KG): ");
            decimal.TryParse(Console.ReadLine(), out decimal weight);

            Console.Write("Delivery Fee (EGP): ");
            decimal.TryParse(Console.ReadLine(), out decimal fee);

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingNumber);

            return (code, desc, weight, fee, new DeliveryAddress(city, street, buildingNumber));
        }

        private static StandardShipment ReadStandardShipment()
        {
            var b = ReadBaseShipmentFields();
            return new StandardShipment(b.code, b.desc, b.weight, b.fee, b.address);
        }

        private static ExpressShipment ReadExpressShipment()
        {
            var b = ReadBaseShipmentFields();
            Console.Write("Extra Fee (EGP): ");
            decimal.TryParse(Console.ReadLine(), out decimal extraFee);
            return new ExpressShipment(b.code, b.desc, b.weight, b.fee, b.address, extraFee);
        }

        private static InternationalShipment ReadInternationalShipment()
        {
            var b = ReadBaseShipmentFields();
            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee (EGP): ");
            decimal.TryParse(Console.ReadLine(), out decimal customsFee);

            return new InternationalShipment(b.code, b.desc, b.weight, b.fee, b.address, country, customsFee);
        }
    }
}