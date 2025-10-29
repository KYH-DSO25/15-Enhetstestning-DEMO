
using ElevatorProject;

using System.Diagnostics;

Console.WriteLine("Elevator Test");

//Creating elevator and users instances
Elevator myElevator = new Elevator(200);

Employee Director = new Employee();
Director.IsExecutive = true;
Director.Weight = 100;

Employee Secretary = new Employee();
Secretary.Weight = 160;

//All employers get inside the elevator
myElevator.InUser(Director);
Console.WriteLine("MaxWeight 1 : {0}", myElevator.CurrentWeight);

myElevator.InUser(Secretary);
Console.WriteLine("MaxWeight 2 : {0}", myElevator.CurrentWeight);

//Check if the elevator can run
Console.WriteLine("Elevator reach the max weight allowed? : {0}", myElevator.CheckMaxWeightAllowedReached());

//Check if the elevator can run
Console.WriteLine("This Employee can go to Vip section? : {0}", myElevator.GoToVipSection(Director));
Console.WriteLine("This Employee can go to Vip section? : {0}", myElevator.GoToVipSection(Secretary));

// Keep the console window open in debug mode.
if (Debugger.IsAttached)
{
    Console.WriteLine("\n\nPress any key to exit.");
    Console.ReadKey();
}
