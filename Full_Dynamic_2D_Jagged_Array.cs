using System;
class Full_Dynamic_Jagged_Array{
	static void Main(){
		Console.Write("Enter the size of 2D Jagged Array's Rows: ");
		int r = int.Parse(Console.ReadLine());
		int[][] FK = new int[r][];
		Console.WriteLine("\nEnter the size of Columns for each Rows :- \n")
		for(int s=0;s<FK.Length;s++){
			Console.Write("FK["+s+"] row = ");
			FK[s] = new int[int.Parse(Console.ReadLine())];
		}
		Console.WriteLine();	
		for(int s=0;s<FK.Length;s++){
			for(int k=0;k<FK[s].Length;k++){
				Console.Write("FK ["+s+"]["+k+"] : ");
				FK[s][k] = int.Parse(Console.ReadLine());
			}
			Console.WriteLine();
		}
		
		for(int s=0;s<FK.Length;s++){
			for(int k=0;k<FK[s].Length;k++){
				Console.Write("FK ["+s+"]["+k+"] = "+FK[s][k]+"  ");
			}
			Console.WriteLine();
		}
		Console.WriteLine();
	}
}
