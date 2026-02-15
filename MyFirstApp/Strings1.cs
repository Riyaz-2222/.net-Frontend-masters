using System.Text;

public class Strings1
{
    public static void RunStringDemo(string[] args)
    {
        string s = "Hello, World!";
        // Stings functions
        Console.WriteLine(s.Length); // Length property returns the number of characters in the string.
        Console.WriteLine(s.ToUpper()); // ToUpper() method converts all characters in the string to uppercase.
        Console.WriteLine(s.ToLower()); // ToLower() method converts all characters in the string to lowercase.
        Console.WriteLine(s.Contains("World")); // Contains() method checks if the string contains a specified substring and returns a boolean value.
        Console.WriteLine(s.Replace("World", "C#")); // Replace() method replaces all occurrences of a specified substring with another substring and returns the modified string.
        Console.WriteLine(s.Substring(0, 5)); // Substring() method returns a substring of the string starting from a specified index and with a specified length.
        Console.WriteLine(s.IndexOf("World")); // IndexOf() method returns the zero-based index of the first occurrence of a specified substring within the string, or -1 if the substring is not found.
        Console.WriteLine(s.Split(',')[0]); // Split() method splits the string into an array of substrings based on a specified delimiter and returns the array. In this case, it splits the string at the comma and returns the first part (before the comma).
        Console.WriteLine(s.Trim()); // Trim() method removes all leading and trailing white-space characters from the string and returns the modified string.
        Console.WriteLine(s.StartsWith("Hello")); // StartsWith() method checks if the string starts with a specified substring and returns a boolean value.
        Console.WriteLine(s.EndsWith("!")); // EndsWith() method checks if the string ends with a specified substring and returns a boolean value.  

        Console.WriteLine(String.IsNullOrEmpty(s)); // IsNullOrEmpty() method checks if the string is null or empty and returns a boolean value.

        Console.WriteLine(String.IsNullOrWhiteSpace(s)); // IsNullOrWhiteSpace() method checks if the string is null, empty, or consists only of white-space characters and returns a boolean value.

        s= s.Replace("Hello","Hi");
        Console.WriteLine(s);

        // String comparison
        string s1 = "Hello";        
        string s2 = "hello";
        Console.WriteLine(String.Equals(s1, s2)); // Equals() method compares two strings for equality and returns a boolean value. By default, it performs a case-sensitive comparison.

        Console.WriteLine(String.Equals(s1, s2, StringComparison.OrdinalIgnoreCase)); // This overload of the Equals() method allows you to specify a StringComparison option for case-insensitive comparison.

        Console.WriteLine(s);


        // String Builder
        StringBuilder sb = new StringBuilder(); // StringBuilder is a mutable string class in C#. It allows you to create and manipulate strings without creating new string instances for each modification, which can improve performance when working with large or frequently modified strings.
        sb.Append("Hello"); // Append() method adds a string to the end of the String



        string s3= sb.ToString(); // ToString() method converts the StringBuilder object to a regular string.
        Console.WriteLine(s3);

        var a = int.Parse(s3); // Parse() method converts a string representation of a number to its integer equivalent. If the string cannot be parsed as an integer, it throws a FormatException.
        Console.WriteLine(a);


        // use tryParse no need for try catch block to handle exception if parsing fails
        if(int.TryParse(s3, out int result)) // TryParse() method attempts to parse a string as an integer and returns a boolean value indicating whether the parsing was successful. If successful, it assigns the parsed integer value to the out parameter.
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Parsing failed.");
        }

        double d = 3.14;
        int b = (int)d; // Explicit casting from double to int. This will truncate the decimal part and result in 3.
        int c = Convert.ToInt32(d); // Convert.ToInt32() method converts a double to an integer. This will round the double to the nearest integer, resulting in 3.
    }
}