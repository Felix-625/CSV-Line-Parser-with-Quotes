using System;
using System.Collections.Generic;
using System.Globalization;

namespace CsvParserWithQuotes
{
    public class CsvRecord
    {
        public List<object> Fields { get; private set; } = new List<object>();

        // Parse method: handles quotes, escaped quotes, and numeric conversion
        public void Parse(string line, char delimiter)
        {
            Fields.Clear();

            bool insideQuotes = false;
            string currentField = "";
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '\"')
                {
                    // Handle escaped quotes ("")
                    if (insideQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                    {
                        currentField += "\"";
                        i++; // Skip the next quote
                    }
                    else
                    {
                        insideQuotes = !insideQuotes; // Toggle quote state
                    }
                }
                else if (c == delimiter && !insideQuotes)
                {
                    AddField(currentField);
                    currentField = "";
                }
                else
                {
                    currentField += c;
                }
            }
            // Add last field
            AddField(currentField);
        }

        // Adds a field to the list, converting to int/double if possible
        private void AddField(string rawValue)
        {
            string trimmed = rawValue.Trim();

            // Try integer
            if (int.TryParse(trimmed, out int intVal))
            {
                Fields.Add(intVal);
                return;
            }

            // Try double
            if (double.TryParse(trimmed, NumberStyles.Any, CultureInfo.InvariantCulture, out double dblVal))
            {
                Fields.Add(dblVal);
                return;
            }

            // Otherwise keep as string
            Fields.Add(trimmed);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a CSV line: ");
            string inputLine = Console.ReadLine();

            Console.Write("Enter delimiter (e.g., , or ;): ");
            char delimiter = Console.ReadLine()[0];

            CsvRecord record = new CsvRecord();
            record.Parse(inputLine, delimiter);

            Console.WriteLine("\n--- Parsed Fields ---");
            for (int i = 0; i < record.Fields.Count; i++)
            {
                Console.WriteLine($"Field {i + 1}: {record.Fields[i]} (Type: {record.Fields[i].GetType().Name})");
            }

            Console.WriteLine($"\nTotal fields: {record.Fields.Count}");
        }
    }
}
