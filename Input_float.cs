using System;
class input_float_value{
	static void Main(){
	Console.Write("Enter value of Float S : ");
	string input = Convert.ToSingle(Console.ReadLine());
	if(input.Contains(".")){
		Console.WriteLine("Value of Float S = "+input);
		Console.ReadLine();
	}
	else
		Console.WriteLine("Please enter a float number which contains decimal point/(.)");
		Console.ReadLine();

	}
}