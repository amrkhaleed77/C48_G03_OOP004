#region Q1

/*  1)  What is Abstraction in OOP ?
    Abstraction means hiding complex implementation details and showing 
     only the necessary features to the user.*/


//  2) Why is Abstraction a core pillar of OOP?

/*  Reduces Complexity
 *  improveing maitainanility 
 *  security 
 *  promotes flexability */

#endregion

#region Q2 

/* 1)abstract Class          ||   Interface?
 * key word abstract         ||   interface (no body in methods)
 * Can contain fields        || cannot contain fields
 * Can contain constructors  || Can contain constructors  just Contains only member signatures */




/*  b) When would you choose an Interface instead of an Abstract Class? // ai  بس فاهم والله 

- When you need multiple inheritance (implementing multiple contracts).
- When you only want to define WHAT actions must be done, without sharing state or implementation.*/


/*c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
 
 * NO  doesnot support multiple class inheritance
 * 
 * yes  A class can implement MULTIPLE interfaces. by A: Iinterfaces1 ,interfaces2 */

#endregion

using C48_G03_OOP04;
using C48_G03_OOP04;
using C48_G03_OOP04;
using System;
using System.Net;
namespace C48_G03_OOP04
{
    internal class program
    {
        static void Main(string[] args)
        {
            #region task 2 
            //1DeliveryCenter deliveryCenter = new DeliveryCenter();

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================\n");

            Console.WriteLine("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();
            Console.WriteLine($"\n Driver :{centerName}");
            Console.WriteLine("==========================================\n");


            //standardShipment s1 = new standardShipment("TRACK001", "Standard Package", 10m, 20m, new DeliveryAddress("123 Main St",10, "City"));
            //ExpressShipment e1 =  new ExpressShipment("TRACK002", "Express Package", 15m, 25m, new DeliveryAddress("456 Elm St", 20, "City"), 5m);
            //InternationalShipment i1 = new InternationalShipment("TRACK003", "International Package", 20m, 30m, new DeliveryAddress("789 Oak St", 30, "City"), 10m, "Country", 30);

            //DeliveryCenter deliveryCenter = new DeliveryCenter();
            //deliveryCenter.AddShipment(e1);
            //deliveryCenter.AddShipment(i1);
            //deliveryCenter.AddShipment(s1);


            //   Console.WriteLine("\nStandard Shipment Details:");

            //Console.WriteLine("\nTracking Code: ");
            //string trackingCode = Console.ReadLine();

            //Console.WriteLine("Description: ");
            //string description = Console.ReadLine();

            //Console.WriteLine("Weight: ");
            //decimal weight = decimal.Parse(Console.ReadLine());

            //Console.WriteLine("Delivery Fee: ");
            //decimal deliveryFee = decimal.Parse(Console.ReadLine());

            //Console.WriteLine("Destination Address: ");
            //string destinationAddress = Console.ReadLine();

            //Console.WriteLine("Destination Number: ");
            //int destinationNumber = int.Parse(Console.ReadLine());

            //Console.WriteLine("Destination City: ");
            //string destinationCity = Console.ReadLine();



            //standardShipment shipment = new standardShipment(
            //trackingCode,
            //description,
            //weight,
            //deliveryFee,
            //new DeliveryAddress(destinationAddress, destinationNumber, destinationCity));



            //deliveryCenter.AddShipment(shipment);
            //deliveryCenter.PrintALLshipment();

            //Console.WriteLine("\nEnter Tracking Code to search:");
            //string code = Console.ReadLine();
            //Shipment result = deliveryCenter[code];


            //Console.WriteLine("Enter Tracking Code to remove:");
            //string codeToRemove = Console.ReadLine();
            //Shipment shipmentToRemove = deliveryCenter[codeToRemove];
            //deliveryCenter.RemoveShipment(shipmentToRemove);
            //deliveryCenter.PrintALLshipment();'
            #endregion



            #region task 3 


            /* Driver driver1 = new Driver(1, "John Doe", 1234567890);
             DeliveryCenter DeliveryCenter1 = new DeliveryCenter();




             standardShipment standardShipment1 = new standardShipment("TRACK001", "Standard Package", 10m, 20m, new DeliveryAddress("123 Main St", 10, "City"));
             ExpressShipment ExpressShipment1 = new ExpressShipment("TRACK002", "Express Package", 15m, 25m, new DeliveryAddress("456 Elm St", 20, "City"), 5m);
             InternationalShipment InternationalShipment1 = new InternationalShipment("TRACK003", "International Package", 20m, 30m, new DeliveryAddress("789 Oak St", 30, "City"), 10m, "Country", 30);

             DeliveryCenter center = new DeliveryCenter();


             center.AddShipment(standardShipment1);
             center.AddShipment(ExpressShipment1);
             center.AddShipment(InternationalShipment1);

             center.PrintALLshipment();


             DeliveryHelper.PrintShipmentDetails(standardShipment1);
             Console.WriteLine("==========================================\n");
             DeliveryHelper.PrintShipmentDetails(ExpressShipment1);
             Console.WriteLine("==========================================\n");
             DeliveryHelper.PrintShipmentDetails(InternationalShipment1);

             Console.WriteLine("==========================================\n");

             standardShipment1.weightUpdate(10);
             standardShipment1.weightUpdate(10, 20.5m);

             Console.WriteLine("\n==========================================\n");


             Console.WriteLine("Printing Using Shipment[]\n");
             Shipment[] mixedShipments = new Shipment[]
                      {
                         standardShipment1,
                          ExpressShipment1,
                         InternationalShipment1
                 };

             foreach (Shipment shipment in mixedShipments)
             {
                 shipment.printShipmentDetails();
                 Console.WriteLine();
                 Console.WriteLine("\n==========================================\n");
             }

             PriorityInternationalShipment PriorityInternationalShipment1 = new PriorityInternationalShipment("TRACK004", "Priority International Package", 25m, 35m, new DeliveryAddress("101 Pine St", 40, "City"), "Country");

             PriorityInternationalShipment1.GenerateCustomsReport();
             #endregion

             #region Task 3 


             standardShipment s1 = new standardShipment ("","");  
            */
            #endregion




            #region Task 4 

            standardShipment standardShipment1 = new standardShipment("TRACK001", "Standard Package", 10m, 20m, new DeliveryAddress("123 Main St", 10, "City"));
            ExpressShipment ExpressShipment1 = new ExpressShipment("TRACK002", "Express Package", 15m, 25m, new DeliveryAddress("456 Elm St", 20, "City"), 5m);
            InternationalShipment InternationalShipment1 = new InternationalShipment("TRACK003", "International Package", 20m, 30m, new DeliveryAddress("789 Oak St", 30, "City"), 10m, "Country", 30);


            DeliveryCenter s1 = new DeliveryCenter();

            s1.AddShipment(standardShipment1);
            s1.AddShipment(ExpressShipment1);
            s1.AddShipment(InternationalShipment1);


            Console.WriteLine("\n==========================================");
            Console.WriteLine("shipment details ");
            Console.WriteLine("==========================================\n");

            standardShipment1.printShipmentDetails();
            Console.WriteLine("\n==========================================\n");
            ExpressShipment1.printShipmentDetails();
            Console.WriteLine("\n==========================================\n");
            InternationalShipment1.printShipmentDetails();
            Console.WriteLine("==========================================\n");


            Console.WriteLine(standardShipment1.GetTrackingStatus());
            Console.WriteLine(ExpressShipment1.GetTrackingStatus());
            Console.WriteLine(InternationalShipment1.GetTrackingStatus());


            DeliveryReport s11 = new DeliveryReport();



            Console.WriteLine("\n==========================================");
            Console.WriteLine(" print  insurance cost ");
            Console.WriteLine("==========================================\n");

            s11.PrintInsurance(standardShipment1);
            s11.PrintInsurance(ExpressShipment1);
            s11.PrintInsurance(InternationalShipment1);


            Console.WriteLine("==========================================\n");
            s11.PrintShipment(standardShipment1);
            s11.PrintShipment(ExpressShipment1);
            s11.PrintShipment(InternationalShipment1);


            ITrackable[] trackableShipments = new ITrackable[]
        {
                standardShipment1,
                ExpressShipment1,
                InternationalShipment1
        };
            Console.WriteLine("==========================================\n");

            foreach (ITrackable item in trackableShipments)
            {
                Console.WriteLine(item.GetTrackingStatus());
            }


            IInsurable[] insurableShipments = new IInsurable[]
            {
                standardShipment1,
                ExpressShipment1,
                InternationalShipment1
            };


            Console.WriteLine("==========================================\n");

            foreach (IInsurable item in insurableShipments)
            {

                Console.WriteLine($"Insurance Cost: ${item.CalculateInsurance()}");
            }
            #endregion
        }
    }
}




