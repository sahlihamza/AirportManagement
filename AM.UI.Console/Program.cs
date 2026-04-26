using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interface;
using AM.ApplicationCore.Services;
using System;

// =========================================================
// Question 7 : Constructeur non paramétré + propriétés
// =========================================================
Plane plane1 = new Plane();   // objet non initialisé
plane1.PlaneId = 1;
plane1.Capacity = 180;
plane1.ManufactureDate = new DateTime(2015, 6, 20);
plane1.PlaneType = PlaneType.Airbus;

Console.WriteLine("=== Question 7 ===");
Console.WriteLine(plane1);

// =========================================================
// Question 8 : Constructeur paramétré
// =========================================================
Plane plane2 = new Plane( 250, new DateTime(2018, 3, 10), PlaneType.Boing);
plane2.PlaneId = 2;

Console.WriteLine("\n=== Question 8 ===");
Console.WriteLine(plane2);

// =========================================================
// Question 9 : Initialiseurs d'objet (Object Initializer)
// (après suppression du constructeur paramétré)
// =========================================================
// Sans constructeur paramétré, on peut quand même initialiser
// toutes les propriétés directement grâce aux initialiseurs.
Plane plane3 = new Plane()
{
    PlaneId = 3,
    Capacity = 320,
    ManufactureDate = new DateTime(2020, 11, 5),
    PlaneType = PlaneType.Airbus
};

Console.WriteLine("\n=== Question 9 : Object Initializer ===");
Console.WriteLine(plane3);






Passenger P1 = new Passenger
{ FirstName = "steve", LastName = "jobs", EmailAddress = "steve.jobs@000.us" };
Console.WriteLine("La méthode passenger");
Console.WriteLine(P1.CheckProfile("steve", "jobs"));
Console.WriteLine(P1.CheckProfile("steve","jobs",""));

Staff s1 = new Staff
{
    FirstName = "steve",
    LastName = "jobs",
    EmailAddress = "steve.jobs@000.us"
};

Traveller t1 = new Traveller
{
    FirstName = "steve",
    LastName = "jobs",
    EmailAddress = "steve.jobs@000.us"
};

Console.WriteLine("-----P1------");
P1.PassengerType();
Console.WriteLine("-------S1----");
s1.PassengerType();
Console.WriteLine("------T1-----");
t1.PassengerType();





FlightMethods sf = new FlightMethods();
sf.Flights = TestData.listFlights;

Console.WriteLine("=== Vols vers Paris ===");
foreach (var date in sf.GetFlightDates("Paris"))
{
    Console.WriteLine(date);
}

