
using System.Collections.Generic;

List<int> output = new List<int>();
while (true)
{
    Console.WriteLine("===================================\r\n|| P - Print numbers \r\n|| A - Add a number \r\n|| M - Display mean of the numbers\r\n|| S - Display the smallest number\r\n|| L - Display the largest number \r\n|| C - Clear \r\n|| F - find\r\n|| W - Swap two numbers\r\n|| B - Bubble Sort\r\n|| D - Sort Descending\r\n|| R - for Reverse\r\n|| Q - Quit \r\n===================================");
    string input = Console.ReadLine().ToLower();

    if (input == "p")
    {

        if (output.Count == 0)
        {
            Console.WriteLine("[] - the list is empty");
        }
        else
        {
            Console.Write("[ ");
            for (int i = 0; i < output.Count; i++)  
            {
                Console.Write(output[i] + "  ");
            }
            Console.WriteLine("]");
        }
    }
    else if (input == "a")
{
        Console.Write("Enter a number to add: ");
        int numToAdd = Convert.ToInt32(Console.ReadLine());

        bool found = false;

        // check if the number already exists
        for (int i = 0; i < output.Count; i++)
        {
            if (output[i] == numToAdd)
            {
                found = true;
                break;
            }
        }

        if (found)
        {
            Console.WriteLine($"{numToAdd} already exists in the list");
        }
        else
        {
            output.Add(numToAdd);
            Console.WriteLine($"{numToAdd} added");
        }
       

    }
    else if (input == "m")
    {
        if (output.Count == 0)
        {
            Console.WriteLine("Unable to calculate the mean - no data");
        }
        else
        {
            int sum = 0;
            for (int i = 0; i < output.Count; i++)
            {
                sum += output[i];
            }

            double mean = (double)sum / output.Count;
            Console.WriteLine($"The mean is = {mean}");
        }


    }
    else if (input == "s")
    {
        if (output.Count == 0)
        {
            Console.WriteLine("[] - the list is empty");
        }
        else
        {
            Console.Write("[ ");
            int x = output[0];
            for (int i = 0; i < output.Count; i++)
            {
                if (output[i] < x)
                {
                    x = output[i];
                }
            }

            Console.Write(x);
            Console.WriteLine(" ]");
        }
    }
    else if (input == "l")
    {

        if (output.Count == 0)
        {
            Console.WriteLine("[] - the list is empty");
        }
        else
        {
            Console.Write("[ ");
            int x = output[0];
            for (int i = 0; i < output.Count; i++)
            {
                if (output[i] > x)
                {
                    x = output[i];
                }
            }

            Console.Write(x);
            Console.WriteLine(" ]");
        }

    }
    else if (input == "c")
    {
        output.Clear();
        Console.WriteLine("List has been cleared");
    }
    else if (input == "f")
    {       
        Console.Write("Enter a number to search: ");
        int target = Convert.ToInt32(Console.ReadLine());

        int index = -1;
        for (int i = 0; i < output.Count; i++)
        {
            if (output[i] == target)
            {
                index = i;
                break;
            }
        }

        if (index != -1)
            Console.WriteLine($"{target} found at index {index}");
        else
            Console.WriteLine($"{target} not found in the list");  
    }
    else if ( input == "W" ) 
    {
        Console.Write("Enter first index: ");
        int i = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second index: ");
        int j = Convert.ToInt32(Console.ReadLine());

        if (i >= 0 && i < output.Count && j >= 0 && j < output.Count)
        {
            int temp = output[i];
            output[i] = output[j];
            output[j] = temp;

            Console.WriteLine($"Swapped elements at index {i} and {j}");
        }
        else
        {
            Console.WriteLine("Invalid indexes");
        }
    }
    else if (input == "T") // من محاضرة problem solving
    {
        for (int i = 0; i < output.Count - 1; i++)
        {
            for (int j = 0; j < output.Count - i - 1; j++)
            {
                if (output[j] > output[j + 1])
                {
                    int temp = output[j];
                    output[j] = output[j + 1];
                    output[j + 1] = temp;
                }
            }
        }
        Console.WriteLine("List sorted ascending");
    }
    else if (input == "D") // من محاضرة problem solving
    {
        for (int i = 0; i <output.Count - 1; i++)
        {
            for (int j = 0; j < output.Count - i - 1; j++)
            {
                if (output[j] < output[j + 1])
                {
                    int temp = output[j];
                    output[j] = output[j + 1];
                    output[j + 1] = temp;
                }
            }
        }
        Console.WriteLine("List sorted descending");
    }
    else if (input == "R") // R for Reverse // help me to chat gpt  
    {
        for (int i = 0; i < output.Count / 2; i++)
        {
            int j = output.Count - 1 - i;
            int temp = output[i];
            output[i] = output[j];
            output[j] = temp;
        }
        Console.WriteLine("List reversed");
    }
    else if (input == "q")
    {
        Console.WriteLine("goodbye");
        break;
    }
    else
    {
        Console.WriteLine("Unknown selection, please try again");
    }
}