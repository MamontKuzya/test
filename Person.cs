using System;

namespace mainTest;

class Person
{
	private string name;
	private int age;
	private string skinColor;

	public Person()
	{
		name = "Unknown";
		age = 0;
		skinColor = "Unknown";
	}

	public Person(string name) : this(name, 0, "Unknown") {}
	public Person(string name, int age) : this(name, age, "Unknown") {}
	public Person(string name, int age, string skinColor)
	{
		this.name = name;
		this.age = age;
		this.skinColor = skinColor;
	}

	public void PrintInfo()
	{
		Console.WriteLine("Name: " + name);
		Console.WriteLine("Age: " + age);
		Console.WriteLine("Skin color: " + skinColor);
	}
}