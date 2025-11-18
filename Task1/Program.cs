using System;

class Student
{
	
	public string name;
	public int age;
	public string address;

	public static string collegeName = "Itahari International College";
}

class Program
{
	static void Main(string[] args)
	{
		
		Student s1 = new Student();
		s1.name = "Samir";
		s1.age = 21;
		s1.address = "Jhapa";

		
		
		Student s2 = new Student();
		s2.name = "	Munna";
		s2.age = 25;
		s2.address = "New  york";

		
		Console.WriteLine(" Student 1 ");
		Console.WriteLine("Name: " + s1.name);
		Console.WriteLine("Age: " + s1.age);
		Console.WriteLine("Address: " + s1.address);

	
		Console.WriteLine("Student 2 ");
		Console.WriteLine("Name: " + s2.name);
		Console.WriteLine("Age: " + s2.age);
		Console.WriteLine("Address: " + s2.address);

		Console.WriteLine("College Name: " + Student.collegeName);
	}
}