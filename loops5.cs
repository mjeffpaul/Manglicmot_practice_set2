sum of odd digits:

//

Console.Write("Enter a number: ");
int number = Convert.ToInt32(Console.ReadLine());

int sum = 0;

while (number > 0)
{
    int digit = number % 10;

    if(digit % 2 != 0)
    {
        sum += digit;
    }
    number /= 10;
}
    Console.WriteLine($"The sum of odd digits is: {sum}");

//

Console.Write("Enter a number: ");
int number = Convert.ToInt32(Console.ReadLine());

int sum = 0;

do{
    int digit = number % 10;

    if(digit % 2 != 0)
    {
        sum += digit;
    }
    number /= 10;
}while(number > 0);
Console.WriteLine($"The sum of odd digits is: {sum}");
