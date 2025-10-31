namespace C__Basics_05
{

    ///Q01
    ///

    enum DaysOfWeek: long
    {
        Sunday = 1,
        Monday = 2,
        Tuesday = 3,
        Wednesday = 4,
        Thursday = 5,
        Friday = 6,
        Saturday = 7
    }
    //Q02
      
    // Define the enum with the four seasons
    enum Season
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }
    //Q04

    [Flags]
    enum Permissions
    {
        None = 0,
        Read = 1 << 0,   // 1
        Write = 1 << 1,   // 2
        Delete = 1 << 2,   // 4
        Execute = 1 << 3    // 8
    }
    //Q05
    // Define the enum with basic colors
    enum Colors
    {
        Red,
        Green,
        Blue
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q01
            //Console.WriteLine("Days of the week:");

            //// Iterate over all values of the WeekDays enum
            //foreach (DaysOfWeek day in Enum.GetValues(typeof(DaysOfWeek)))
            //{
            //    Console.WriteLine(day);
            //}
            #endregion


            #region Q02
            //Console.Write("Enter a season (Spring, Summer, Autumn, Winter): ");
            //string input = Console.ReadLine();

            //// Try to parse the user input into the Season enum (case-insensitive)
            //if (Enum.TryParse<Season>(input, true, out Season season))
            //{
            //    string range = season switch
            //    {
            //        Season.Spring => "March to May",
            //        Season.Summer => "June to August",
            //        Season.Autumn => "September to November",
            //        Season.Winter => "December to February",
            //        _ => throw new ArgumentOutOfRangeException()
            //    };

            //    Console.WriteLine($"{season}: {range}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid season name. Please enter Spring, Summer, Autumn, or Winter.");
            //}


            #endregion

            #region Q04

            //// Create a Permissions variable with no permissions
            //Permissions userPerms = Permissions.None;
            //Console.WriteLine($"Initial: {userPerms}");  // None

            //// Add Read and Write
            //userPerms |= Permissions.Read | Permissions.Write;
            //Console.WriteLine($"After adding Read & Write: {userPerms}");
            //// Output: Read, Write

            //// Check if specific permissions exist
            //Console.WriteLine($"Has Read?    {(userPerms.HasFlag(Permissions.Read) ? "Yes" : "No")}");
            //Console.WriteLine($"Has Execute? {(userPerms.HasFlag(Permissions.Execute) ? "Yes" : "No")}");
            //// Output: Has Read? Yes; Has Execute? No

            //// Remove Write
            //userPerms &= ~Permissions.Write;
            //Console.WriteLine($"After removing Write: {userPerms}");
            //// Output: Read

            //// Add Delete and Execute
            //userPerms |= Permissions.Delete | Permissions.Execute;
            //Console.WriteLine($"After adding Delete & Execute: {userPerms}");
            //// Output: Read, Delete, Execute

            //// Final checks
            //Console.WriteLine($"Has Delete?  {(userPerms.HasFlag(Permissions.Delete) ? "Yes" : "No")}");
            //Console.WriteLine($"Has Write?   {(userPerms.HasFlag(Permissions.Write) ? "Yes" : "No")}");

            #endregion

            #region Q05

            Console.Write("Enter a color name (Red, Green, Blue): ");
            string input = Console.ReadLine();

            // Try to parse the input into the Colors enum (case-insensitive)
            if (Enum.TryParse<Colors>(input, true, out Colors color))
            {
                Console.WriteLine($"{color} is a primary color.");
            }
            else
            {
                Console.WriteLine($"{input} is not a primary color.");
            }
            #endregion

        }
    }
}
