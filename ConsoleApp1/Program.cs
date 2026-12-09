//This program get the month and the day.
//Then it shows you what day of the week it is.
Console.Clear();
Console.WriteLine("Is this year a leap year?");
Console.WriteLine("if yes enter {1}");
Console.WriteLine("If not enter {2}");
var leap = Convert.ToInt32(Console.ReadLine());
Console.Write("month: ");
var month = Convert.ToInt32(Console.ReadLine());
if (month > 12 || month < 1)
{
    Console.WriteLine("Error!");
    Console.WriteLine("Please enter a number from 1 to 12");
}
else
{
    Console.Write("day: ");
    var day = Convert.ToInt32(Console.ReadLine());
    if (day <= 0)
    {
        Console.WriteLine("Eror! ");
        Console.WriteLine("Please enter a number more than 0");
    }
    else
    {
        var date = 10;
        if (month <= 6)
        {
            if (day > 31)
            {
                Console.WriteLine("Eror! ");
                Console.WriteLine("This month onely has 31 days");
                Console.WriteLine("Please enter a number from 1 to 31");
            }
            else
            {
                date = (month - 1) * 31 + day;
                date = date % 7;
            }
        }
        else
        {
            if (month < 12)
            {
                if (day > 30)
                {
                    Console.WriteLine("Eror! ");
                    Console.WriteLine("This month onely has 30 days");
                    Console.WriteLine("Please enter a number from 1 to 30");
                }
                else
                {
                    date = (month - 1) * 30 + day + 6;
                    date = date % 7;
                }
            }
            else
            {
                if (leap == 1)
                {
                    if (day > 30)
                    {
                        Console.WriteLine("Eror! ");
                        Console.WriteLine("This month in this year onely" +
                        "has 30 days");
                        Console.WriteLine("Please enter a number from 1 to 30");
                    }
                    else
                    {
                        date = (month - 1) * 30 + day + 6;
                        date = date % 7;
                    }
                }
                else
                {
                    if (day > 29)
                    {
                        Console.WriteLine("Eror! ");
                        Console.WriteLine("This month onely" +
                        "has 29 days");
                        Console.WriteLine("Please enter a number" +
                        "from 1 to 29");
                    }
                    else
                    {
                        date = (month - 1) * 29 + day + 17;
                        date = date % 7;
                    }
                }
            }
        }
        if (date == 0)
        {
            Console.WriteLine("Tuesday");
        }
        else
        {
            if (date == 1)
            {
                Console.WriteLine("Wednesday");
            }
            else
            {
                if (date == 2)
                {
                    Console.WriteLine("Thursday");
                }
                else
                {
                    if (date == 3)
                    {
                        Console.WriteLine("Friday");
                    }
                    else
                    {
                        if (date == 4)
                        {
                            Console.WriteLine("Saturday");
                        }
                        else
                        {
                            if (date == 5)
                            {
                                Console.WriteLine("Sunday");
                            }
                            else
                            {
                                if (date == 6)
                                {
                                    Console.WriteLine("Monday");
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}