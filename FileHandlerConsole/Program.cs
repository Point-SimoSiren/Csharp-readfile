// See https://aka.ms/new-console-template for more information
Console.WriteLine("*** Welcome to save names in a file ***");

// Filename
string path = "names.txt";

// Ask user to give a text to save
Console.Write("Give a text to save: ");

// Read the text user has written
string text = Console.ReadLine() ?? "";

// Write file and iclude written text and add a new line (line change)
File.AppendAllText(path, text + Environment.NewLine);


// Reading the names from the file and listing them in the application
Console.WriteLine("\nSaved texts:");

foreach (string line in File.ReadAllLines(path))
{
    Console.WriteLine(line);
}