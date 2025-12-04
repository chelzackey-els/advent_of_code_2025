using System;
using System.IO;

class SecretEntrance
{

// main method
    static void Main(string[] args)
    {
        string input_data;
        if (args.Length > 0)
        {
            input_data = args[0];
        }
        else
        {
            input_data = "../input/day1_input.txt";
        }

        // Read the input file
        string[] lines = {};
        try {
            lines = File.ReadAllLines(input_data);
        } catch (IOException e) {
            Console.WriteLine($"Error reading input file {input_data}: {e.Message}");
            Environment.Exit(1);
        }
        // Initialize starting position
        int dial = 50;
        int zero_count = 0;
        // Begin turning dial to crack code
        foreach (string line in lines)
        {
            char direction = line[0];
            string turns_str = line[1..];
            int turns = int.Parse(turns_str);

            if (direction=='L'){
                dial = (dial - turns) % 100;
            }
            else if (direction == 'R')
            {
                dial = (dial + turns) % 100;
            }
            else
            {
                // Invalid direction
                Console.WriteLine($"Invalid direction '{direction}' in line: {line}");
            }

            if (dial == 0) {
                zero_count++;
            }
        }
        Console.WriteLine($"Number of times dial reached 0: {zero_count}");
    }
}