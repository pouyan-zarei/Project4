//This program get the number of a month and give the number of days
Console.Clear();
Console.Write("Month number:  ");
var number = Convert.ToInt32(Console.ReadLine());
if (number > 12 || number < 1)
{
    Console.WriteLine("Eror! ");
    Console.Write("Please enter a number from 1 to 12");
}
else
{
    if (number <= 6)
    {
        Console.WriteLine("This month has 31 days");
    }
    else
    {
        if (number != 12) 
        {
            Console.WriteLine("this month has 30 days");
        }
        else
        {
            {
                Console.WriteLine("This month has 29 days");
            }
        }
    }
}