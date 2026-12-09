Console.Clear();
Console.Write("Month: ");
var month = Convert.ToInt32(Console.ReadLine());
if (month > 12 || month < 1)
{
    Console.WriteLine("Eror!");
    Console.Write("Please enter a number from 1 to 12 ");
}
else
{
    if (month <= 3)
    {
        Console.WriteLine("Spring");
    }
    else
    {
        if (month <= 6)
        {
            Console.WriteLine("summer");
        }
        else
        {
            if (month <= 9)
            {
                Console.WriteLine("autumn");
            }
            else
            {
                Console.WriteLine("winter");
            }
        }
    }
}