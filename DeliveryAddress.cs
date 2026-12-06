using System;

namespace Smart_Delivery_Management_System
{
    public class DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }

        public DeliveryAddress(string street, string city, string postalCode)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
        }
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public double DeliveryFee { get; set; }

        public DeliveryAddress Address { get; private set; }

        public Shipment(string trackingCode, string description, double weight, double deliveryFee,
                        string street = "12 Nile St", string city = "Cairo", string postalCode = "11511")
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = new DeliveryAddress(street, city, postalCode);
        }

        public virtual double EstimatedCost => DeliveryFee + (Weight * 5);

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee,
                                string street = "12 Nile St", string city = "Cairo", string postalCode = "11511")
            : base(trackingCode, description, weight, deliveryFee, street, city, postalCode)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class ExpressShipment : Shipment
    {
        public double ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, double weight, double deliveryFee, double extraFee,
                               string street = "45 Tahrir St", string city = "Giza", string postalCode = "12311")
            : base(trackingCode, description, weight, deliveryFee, street, city, postalCode)
        {
            ExtraFee = extraFee;
        }

        public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public double CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee,
                                     string destinationCountry, double customsFee,
                                     string street = "88 Airport Rd", string city = "Alexandria", string postalCode = "21500")
            : base(trackingCode, description, weight, deliveryFee, street, city, postalCode)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override double EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report generated for {TrackingCode} -> {DestinationCountry}");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight, double deliveryFee,
                                             string destinationCountry, double customsFee)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Express Customs Clearance Report for {TrackingCode} -> {DestinationCountry}");
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public DateTime DeliveredAt { get; set; }

        public CompletedShipment(string trackingCode, string description, double weight, double deliveryFee, DateTime deliveredAt)
            : base(trackingCode, description, weight, deliveryFee)
        {
            DeliveredAt = deliveredAt;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Delivered At  : {DeliveredAt:yyyy-MM-dd}");
        }
    }

    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;

        public Driver Driver { get; set; }

        public DeliveryCenter(int capacity = 10)
        {
            shipments = new Shipment[capacity];
            count = 0;
        }

        public void AddShipment(Shipment shipment)
        {
            shipments[count++] = shipment;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                        shipments[j] = shipments[j + 1];

                    shipments[--count] = null;
                    return true;
                }
            }
            return false;
        }

        public Shipment this[int index] => shipments[index];

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================\n");
            Console.WriteLine($"Driver : {Driver?.FullName}\n");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("------------------------------------------\n");
                shipments[i].PrintShipment();
                Console.WriteLine();
            }
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment?.PrintShipment();
        }
    }
}