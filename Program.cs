Console.WriteLine("Enter English Marks: ");
int english = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter Hindi Marks: ");
int hindi = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter Marathi Marks: ");
int marathi = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter Maths Marks: ");
int maths = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter History Marks: ");
int history = Convert.ToInt32(Console.ReadLine());

int total = english + hindi + marathi + maths + history;

Console.WriteLine("Total Marks: ");

if( english > 35 && hindi > 35 && marathi > 35 &&  maths > 35 && history > 35 )
{
    Console.WriteLine("Result: Pass ");
}
else 
{
    Console.WriteLine("Result: Fail ");
}
