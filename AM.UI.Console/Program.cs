using AM.ApplicationCore.Domain;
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

