using System;
class SK_Non_Static{
	void SK(){
		Console.WriteLine("Hello SK from non static UDF Function");
	}
	static void Main(){
		SK_Non_Static obj = new SK_Non_Static();
		obj.SK();
	}
}