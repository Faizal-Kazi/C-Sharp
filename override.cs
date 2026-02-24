using System;
class method_override
{
	static void Main()
	{
		pqr p=new pqr();
		p.method(10);
		p.method(20);
		Console.ReadLine();
	}
}
public class abc
{
	public virtual void method (int a)
	{
		Console.WriteLine("hi method");
	}
}
public class pqr : abc
{
	public override void method (int a)
	{
		Console.WriteLine("hello method");
	}
}