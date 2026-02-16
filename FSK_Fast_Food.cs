using System;
class FSK_Fast_Food{
	static int Pizza = 499;
	static int Burger = 299;
	static int Panipuri = 199;
	static int Sevpuri = 209;
	static int Samosa = 199;
	
	static void Food_Function(string name,int price){
		Console.WriteLine("|----------------------------|");
		Console.WriteLine("|Description\t|\tPrice|");
		Console.WriteLine("|{0}\t\t|\t {1} |",name,price);
		Console.WriteLine("|----------------------------|");
		Console.Write("\nDo you Want To Buy : ");
		char ny = char.Parse(Console.ReadLine());
		
		if(ny == 'y' || ny == 'Y'){
			Bill(name,price);
		}
	}
	
	static void Bill(string name,int price){
		Console.Write("Enter Quantity Of Your Order : ");
		int quantity = int.Parse(Console.ReadLine());
		if(price == 499){
			int total_pizza_price = (quantity*price);
			Console.WriteLine("Description\tQuantity\tPrice\tTotal");
			Console.WriteLine("{0}\t\t{1}\t\t{2}\t{3}",name,quantity,price,total_pizza_price);
		}
		else if(price == 299){
			int total_barger_price = (quantity*price);
		}
		else if(price == 199){
			int total_panipuri_price = (quantity*price);
		}
		else if(price == 209){
			int total_sevpuri_price = (quantity*price);
		}
		else{
			int total_samosa_price = (quantity*price);
		}
		
	}
	static void Main(){
		char yn;
		do{
			Console.WriteLine("\t*****Welcome to FSK 7 Stars Fast Food*****\t");
			Console.WriteLine("\t*****FSK Fast Food Menu*****\t\n");
			Console.WriteLine("[1] Enter for Pizza");
			Console.WriteLine("[2] Enter for Burger");
			Console.WriteLine("[3] Enter for Panipuri");
			Console.WriteLine("[4] Enter for Sevpuri");
			Console.WriteLine("[5] Enter for Samosa");
			Console.WriteLine("[0] Enter for  Exit\n");
			
			Console.Write("Enter Your Choice : ");
			int choice = int.Parse(Console.ReadLine());
			
			switch(choice){
				case 1:
					Console.WriteLine("\nWelcome FSK 7 Stars Pizza\n");
					Food_Function("Pizza",Pizza);
					break;
				
				case 2:
					Console.WriteLine("\nWelcome FSK 7 Stars Burger\n");
					Food_Function("Burger",Burger);
					break;
					
				case 3:
					Console.WriteLine("\nWelcome FSK 7 Stars Panipuri\n");
					Food_Function("Panipuri",Panipuri);
					break;
					
				case 4:
					Console.WriteLine("\nWelcome FSK 7 Stars Sevpuri\n");
					Food_Function("Sevpori",Sevpuri);
					break;
					
				case 5:
					Console.WriteLine("\nWelcome FSK 7 Stars Samosa\n");
					Food_Function("Samosa",Samosa);
					break;
					
				case 0:
					Console.WriteLine("\nThanks For Visit");
					break;
					
				default:
					Console.WriteLine("Kindly Chose As Above Menu");
					break;
								
			} 
			Console.WriteLine("Do You Want To Continue [y/n] : ");
			yn = char.Parse(Console.ReadLine());
		}while(yn == 'y' || yn == 'Y');
		Console.ReadLine();
	}
}