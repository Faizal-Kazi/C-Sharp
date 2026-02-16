using System;
class Array_2D{
	static void Main(){

		Console.Write("Enter Number of Raws of Array : ");
		int rows = int.Parse(Console.ReadLine());
		Console.Write("Enter Number of Columns of Array : ");
		int columns = int.Parse(Console.ReadLine());
		int[,] SK = new int[raw,column];
		Console.WriteLine("Enter elements(values of 2d Array :-");  
		for(int s=0;s<rows;s++){
			for(int k=0;k<columns;k++){
				Console.Write("SK["+s+","+k+"] : ");
				SK[s,k] = int.Parse(Console.ReadLine());
			}
			Console.WriteLine();
		}
		
		for(int s=0;s<SK.GetLength(0);s++){
			for(int k=0;k<SK.GetLength(1);k++){
				Console.Write("SK["+s+","+k+"] : ");
				Console.Write(SK[s,k]);
			}
			Console.WriteLine();
		}
	}
}