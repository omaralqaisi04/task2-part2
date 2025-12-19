Console.WriteLine("Write your Name");
string Name = Console.ReadLine();

Console.WriteLine("Write your Age");
short Age = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Write your Salary");
decimal MonthlySalary = Convert.ToDecimal(Console.ReadLine());


Console.WriteLine("Write your The number of daily working hours");
float TheNumOfWorking = Convert.ToSingle(Console.ReadLine());

Console.WriteLine("How many hours days do you work");
short Dayes = Convert.ToInt16(Console.ReadLine());


Console.WriteLine("..........................................................");

decimal AnnualSalary = MonthlySalary * 12;


float TheNumOfWorkingYear = (TheNumOfWorking * 30) * 12;

float MonthlyHours = TheNumOfWorking * 30;

decimal AvgDaily = MonthlySalary / 30;

int YourAgeAfter4years = Age + 4;

;









Console.WriteLine($"your AnnualSalary is : {AnnualSalary} ");
Console.WriteLine($"Number of annual working hours : {TheNumOfWorkingYear}");
Console.WriteLine($"your average daily income is: {AvgDaily}");
Console.WriteLine($"Your age after four years is: {YourAgeAfter4years}");
Console.WriteLine($"The number of monthly working hours: {MonthlyHours}");





