using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4
{
    internal delegate int ComparisonDelegate(Person p1, Person p2);

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            {
                new Person("Alice", 30),
                new Person("Bob", 25),
                new Person("Charlie", 35)
            };
            ComparisonDelegate conparesonByName = (p1, p2)
                => p1.Name.CompareTo(p2.Name);
            ComparisonDelegate comparisonByAge = (p1, p2)
                => p2.Age.CompareTo(p1.Age);
            Console.WriteLine("Sorting by Name:");
            SortAndDisplay(people, conparesonByName);
            Console.WriteLine("\nSorting by Age:");
            SortAndDisplay(people, comparisonByAge);

        }
        static void SortAndDisplay(List<Person> people, ComparisonDelegate comparison)
        {
            var sortedPeople = people.OrderBy(p => p, Comparer<Person>.Create((p1, p2) 
                => comparison(p1, p2))).ToList();
            foreach (var person in sortedPeople)
            {
                Console.WriteLine($"{person.Name}, {person.Age}");
            }
        }
    }
}