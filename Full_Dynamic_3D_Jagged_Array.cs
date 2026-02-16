using  System;
class Jagged_3D_Arr{
	static void Main(){
		Console.Write("Enter The Dimensions Size of 3D Jagged Array : ");
		int d = int.Parse(Console.ReadLine());
		int[][][] FK = new int[d][][];
		Console.WriteLine("\nEnter The Row Size for each Dimensions : \n");  
		
		for(int s=0;s<FK.Length;s++){
			Console.Write("FK[{0}] : ",s);
			FK[s] = new int[int.Parse(Console.ReadLine())][];
		}
		
		Console.WriteLine("\nEnter the Columns Size for each Rows");
		for(int s=0;s<FK.Length;s++){
			for(int k=0;k<FK[s].Length;k++){
				Console.Write("FK[{0}][{1}] : ",s,k);
				FK[s][k] = new int[int.Parse(Console.ReadLine())];
			}                             
			Console.WriteLine();
		}

		Console.WriteLine("\nGet all the Elements from the User");
		for(int s=0;s<FK.Length;s++){
			for(int k=0;k<FK[s].Length;k++){
				for(int f=0;f<FK[s][k].Length;f++){
                Console.Write("FK[{0}][{1}][{2}] : ",s,k,f);
				FK[s][k][f] = int.Parse(Console.ReadLine());
				}
				Console.WriteLine();
			}
			Console.WriteLine();
		}	
		
		Console.WriteLine("\nPrint all the Elements");
		for(int s=0;s<FK.Length;s++){
			for(int k=0;k<FK[s].Length;k++){
				for(int f=0;f<FK[k].Length;f++){
                Console.Write("FK[{0}][{1}][{2}] : {3}  ",s,k,f,FK[s][k][f]);
				}
				Console.WriteLine();
			}
			Console.WriteLine();
		}
	}
}