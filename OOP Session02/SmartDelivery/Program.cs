using System;

namespace SmartDelivery
{
    // Value object: stays a struct (as required).
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";
    }

    // ===================== Base class =====================
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get => _trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // virtual so derived shipments can include their own fees.
        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        // Constructor overloading
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50m,
                   new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            // Safe valid defaults, so invalid input never leaves an invalid object.
            _trackingCode = "UNKNOWN";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50m;
            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // ===================== Derived classes =====================
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = "Unknown";
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }

    // ===================== DeliveryCenter =====================
    public class DeliveryCenter
    {
        private const int Capacity = 20;
        private readonly Shipment?[] _shipments = new Shipment?[Capacity];

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = string.IsNullOrWhiteSpace(centerName) ? "Unknown Center" : centerName;
        }

        // Indexer by position
        public Shipment? this[int index]
        {
            get => (index < 0 || index >= Capacity) ? null : _shipments[index];
            set
            {
                if (index >= 0 && index < Capacity)
                    _shipments[index] = value;
            }
        }

        // Indexer by tracking code
        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (var s in _shipments)
                    if (s != null && s.TrackingCode == trackingCode)
                        return s;
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) return false;
            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            bool any = false;
            foreach (var s in _shipments)
            {
                if (s == null) continue;
                any = true;
                s.PrintShipment();
                Console.WriteLine();
            }
            if (!any) Console.WriteLine("No shipments stored.\n");
        }
    }

    // ===================== Program =====================
    internal class Program
    {
        static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.WriteLine("Value cannot be empty, try again.");
            }
        }

        static decimal ReadDecimal(string prompt, bool allowZero = false)
        {
            while (true)
            {
                if (decimal.TryParse(ReadString(prompt), out decimal v) && (allowZero ? v >= 0 : v > 0))
                    return v;
                Console.WriteLine(allowZero ? "Enter a number >= 0." : "Enter a number greater than 0.");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                if (int.TryParse(ReadString(prompt), out int v) && v >= 0) return v;
                Console.WriteLine("Enter a valid whole number.");
            }
        }

        // Reads the data shared by every shipment type.
        static (string code, string desc, decimal weight, decimal fee, DeliveryAddress addr) ReadCommon()
        {
            string code = ReadString("Tracking Code: ");
            string desc = ReadString("Description: ");
            decimal weight = ReadDecimal("Weight: ");
            decimal fee = ReadDecimal("Delivery Fee: ");
            string city = ReadString("City: ");
            string street = ReadString("Street: ");
            int building = ReadInt("Building Number: ");
            return (code, desc, weight, fee, new DeliveryAddress(city, street, building));
        }

        static void Main()
        {
            string centerName = ReadString("Enter Delivery Center Name: ");
            var center = new DeliveryCenter(centerName);

            Console.WriteLine("\nEnter Standard Shipment Data");
            var c = ReadCommon();
            var standard = new StandardShipment(c.code, c.desc, c.weight, c.fee, c.addr);

            Console.WriteLine("\nEnter Express Shipment Data");
            c = ReadCommon();
            decimal extra = ReadDecimal("Extra Fee: ", allowZero: true);
            var express = new ExpressShipment(c.code, c.desc, c.weight, c.fee, c.addr, extra);

            Console.WriteLine("\nEnter International Shipment Data");
            c = ReadCommon();
            string country = ReadString("Destination Country: ");
            decimal customs = ReadDecimal("Customs Fee: ", allowZero: true);
            var international = new InternationalShipment(c.code, c.desc, c.weight, c.fee, c.addr, country, customs);

            foreach (Shipment s in new Shipment[] { standard, express, international })
                Console.WriteLine(center.AddShipment(s)
                    ? $"\nShipment {s.TrackingCode} added successfully."
                    : "\nDelivery center is full.");

            Console.WriteLine($"\n--- All Shipments in {center.CenterName} ---");
            center.PrintAllShipments();

            string search = ReadString("Enter a tracking code to search: ");
            Shipment? found = center[search];
            Console.WriteLine(found == null
                ? "Shipment not found."
                : $"Shipment found: {found.TrackingCode} - {found.Description}");

            string toRemove = ReadString("\nEnter a tracking code to remove: ");
            Console.WriteLine(center.RemoveShipment(toRemove)
                ? "Shipment removed successfully."
                : "Shipment not found, nothing removed.");

            Console.WriteLine("\n--- Remaining Shipments ---");
            center.PrintAllShipments();
        }
    }
}
