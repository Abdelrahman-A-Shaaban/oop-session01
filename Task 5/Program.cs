using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace Task_5
{

    #region Part 01 : Theoretical Questions

    #region Question 1
    // a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
    // DeliveryAddress is a value type, Copying it creates independent copy, modifying one variable doesn't affect the other




    //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
    // Customer is a reference type, Copying it copies the reference, both variables refer to the same object, Modifying
    // one object affects the other
    #endregion

    #region Question 2
    // a) Identify at least three problems with this design from an encapsulation perspective.
    // All fields are public, so anyone can directly access and modify them.
    // Didn't implement properties to control access to the fields.
    // Didn't use validation to prevent invalid values.




    // b) How can private fields and public properties improve this design?
    // Its so important to use private fields and public properties to encapsulate the data, allowing
    // to control access and validation.

    //public class Student
    //{
    //    private int age;

    //    public int Age
    //    {
    //        get { return age; }
    //        set
    //        {
    //            if (value >= 18)
    //                age = value;
    //        }
    //    }
    //}
    #endregion


    #endregion

    #region Part 02 : Practical Questions

    using System;

    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        private string msg;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            msg = $"{BuildingNumber} {Street}, {City}";
            return msg;
        }
    }

    public struct Shipment
    {
        public string TrackingCode { get; }
        public string Description { get; private set; }
        public double Weight { get; private set; }
        public decimal DeliveryFee { get; private set; }
        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (decimal)(Weight * 5);
            }
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        public Shipment(string trackingCode, string description,
            double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;

            if (string.IsNullOrWhiteSpace(description))
                Description = "Unknown";
            else
                Description = description;

            if (weight > 0)
                Weight = weight;
            else
                Weight = 1;

            if (deliveryFee > 0)
                DeliveryFee = deliveryFee;
            else
                DeliveryFee = 50;

            Destination = destination;
        }

        public void UpdateDescription(string newDescription)
        {
            if (!string.IsNullOrWhiteSpace(newDescription))
                Description = newDescription;
        }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public struct DeliveryCenter
    {
        public Shipment[] Shipments { get; private set; }

        public DeliveryCenter()
        {
            Shipments = new Shipment[10];
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < Shipments.Length; i++)
            {
                if (Shipments[i].TrackingCode == null)
                {
                    Shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public Shipment GetShipment(int index)
        {
            if (index >= 0 && index < Shipments.Length)
                return Shipments[index];

            return default;
        }

        public Shipment FindShipment(string trackingCode)
        {
            for (int i = 0; i < Shipments.Length; i++)
            {
                if (Shipments[i].TrackingCode == trackingCode)
                    return Shipments[i];
            }

            return default;
        }
    }

    class Program
    {
        static void Main()
        {
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = Convert.ToInt32(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(
                    city, street, buildingNumber
                );

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.");
                else
                    Console.WriteLine("\nDelivery Center is full.");
            }

            Console.WriteLine("\n----- All Shipments -----");

            for (int i = 0; i < 3; i++)
            {
                center.GetShipment(i).PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment result = center.FindShipment(searchCode);

            if (result.TrackingCode != null)
            {
                Console.WriteLine(
                    $"\nShipment found: {result.TrackingCode} - {result.Description}"
                );
            }
            else
            {
                Console.WriteLine("\nShipment not found.");
            }

            Console.WriteLine("\n----- Struct Copy Test -----");

            DeliveryAddress original = new DeliveryAddress(
                "Cairo", "Tahrir Street", 15
            );

            DeliveryAddress copy = original;

            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine("Original Address: " + original.GetFullAddress());
            Console.WriteLine("Copied Address: " + copy.GetFullAddress());
        }
    }



    #endregion

}
