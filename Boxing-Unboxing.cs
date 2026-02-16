using System;
class Boxing{
	static void Main(){
		int s = 99;
		object o = s;//Boxing (implicit)
		int k = (int)o;//Unboxing (Explicit)
		Console.WriteLine("Value of Int S = "+s);
		Console.WriteLine("Value of Object O = "+o);
		Console.WriteLine("Value of int  k = "+k);
		Console.ReadLine();
	}
}