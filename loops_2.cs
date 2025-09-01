print odd numbers from 1 to 50:
 for (int i = 1; i <= 50; i++)
 {
    if (i % 2 != 0)
    {
        Console.Write(i + " ");
    }
 }
 
 //

 int i = 1;
 while(i<=50){
    if(i % 2 != 0)
    {
    Console.WriteLine(i);
    i++;
    }
 }

//

 int i = 1;
 do{
    if(i % 2 != 0)
    {
        Console.WriteLine(i);
    }
    i++;
 } while (i <= 50)