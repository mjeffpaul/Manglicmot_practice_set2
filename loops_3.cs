power of a number:
 Console.WriteLine("Enter the base number: ");
 int baseNum = Convert.ToInt32(Console.ReadLine());

 Console.WriteLine("Enter the exponent: ");
 int exponent = Convert.ToInt32(Console.ReadLine());

 long result = 1;

 for(int i = 1; i <= exponent; i++)
 {
    result *= baseNum;
 }

 Console.WriteLine($"{baseNum}^{exponent} = {result}");

// 

 Console.WriteLine("Enter the base number: ");
 int baseNum = Convert.ToInt32(Console.ReadLine());

 Console.WriteLine("Enter the exponent: ");
 int exponent = Convert.ToInt32(Console.ReadLine());

 int i = 1;

 long result = 1;

 while(i <= exponent){
    result *= baseNum;
    i++;
 }Console.WriteLine($"{baseNum}^{exponent} = {result}");

 //

 Console.WriteLine("Enter the base number: ");
 int baseNum = Convert.ToInt32(Console.ReadLine());

 Console.WriteLine("Enter the exponent: ");
 int exponent = Convert.ToInt32(Console.ReadLine());

 int i = 1;

 long result = 1;

 do{
    result *= baseNum;
    i++;
 }while(i <= exponent);
 Console.WriteLine($"{baseNum}^{exponent} = {result}");