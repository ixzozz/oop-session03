

//Q1

//A - Overloading : wegod aktr mn method gwa el class bs Parameters mo5tlf 
//B - Overriding : Bst5dm nfs el method el mawgoda fl parent class bs b3mlha override fl child class


//Q2

//A - El Compiler hwa el by7dd elmethod el hystd3eha 
//B- btt7dd fe wa2t el runtime 7sb  Actual Object Type 
//C- Sealed msh bt3ml override 3shan hya bt2fl elclass mynf3sh 7d ywrth wrhaha 


using System;

namespace Smart_Delivery_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Enter Driver Info ===");
            int driverId = ReadInt("Driver ID: ");
            string driverName = ReadText("Driver Name: ");
            string driverPhone = ReadText("Driver Phone: ");
            Driver driver = new Driver(driverId, driverName, driverPhone);

            DeliveryCenter center = new DeliveryCenter(10);

            center.Driver = driver;

            Console.WriteLine("\n=== Enter Standard Shipment ===");
            string stdCode = ReadText("Tracking Code: ");
            string stdDesc = ReadText("Description: ");
            double stdWeight = ReadDouble("Weight (KG): ");
            double stdFee = ReadDouble("Delivery Fee: ");
            StandardShipment standard = new StandardShipment(stdCode, stdDesc, stdWeight, stdFee);

            Console.WriteLine("\n=== Enter Express Shipment ===");
            string expCode = ReadText("Tracking Code: ");
            string expDesc = ReadText("Description: ");
            double expWeight = ReadDouble("Weight (KG): ");
            double expFee = ReadDouble("Delivery Fee: ");
            double expExtra = ReadDouble("Extra Fee: ");
            ExpressShipment express = new ExpressShipment(expCode, expDesc, expWeight, expFee, expExtra);

            Console.WriteLine("\n=== Enter International Shipment ===");
            string intCode = ReadText("Tracking Code: ");
            string intDesc = ReadText("Description: ");
            double intWeight = ReadDouble("Weight (KG): ");
            double intFee = ReadDouble("Delivery Fee: ");
            string intCountry = ReadText("Destination Country: ");
            double intCustoms = ReadDouble("Customs Fee: ");
            InternationalShipment international = new InternationalShipment(intCode, intDesc, intWeight, intFee, intCountry, intCustoms);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine("------------------------------------------\n");
            Console.WriteLine("Printing Using DeliveryHelper...\n");

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("\nStandard Shipment Printed Successfully.\n");

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("\nExpress Shipment Printed Successfully.\n");

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("\nInternational Shipment Printed Successfully.\n");

            Console.WriteLine("------------------------------------------\n");
            Console.WriteLine("Updating Weight...\n");
            Console.WriteLine($"Original Weight : {standard.Weight} KG\n");

            double updatedW1 = ReadDouble("Enter new weight (e.g. 5): ");
            standard.UpdateWeight(updatedW1);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG\n");

            double updatedW2 = ReadDouble("Enter base weight (e.g. 5): ");
            double packingW = ReadDouble("Enter extra packing weight (e.g. 0.5): ");
            standard.UpdateWeight(updatedW2, packingW);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG\n");

            Console.WriteLine("------------------------------------------\n");
            Console.WriteLine("Printing Using Shipment[]...\n");
            Shipment[] mixedShipments = new Shipment[] { standard, express, international };

            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
                Console.WriteLine();
            }

            Console.WriteLine("==========================================");

            
        }


        static int ReadInt(string message)
        {
            int result;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid input! Please enter a valid integer: ");
            }
            return result;
        }

        static double ReadDouble(string message)
        {
            double result;
            Console.Write(message);
            while (!double.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid input! Please enter a valid number: ");
            }
            return result;
        }

        static string ReadText(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Invalid input! Field cannot be empty, try again: ");
                input = Console.ReadLine();
            }
            return input;
        }
    }
}