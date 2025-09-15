using System;

public class Person
{
    string? Name { get; set; }
    int Age { get; set; }
    string? FavoriteColor { get; set; }

    public static Person AskQuestions() 
    {
        Person person = new Person();

        person.Name = "UNKNOWN";
        person.Age = 999;
        person.FavoriteColor = "UNKNOWN";
        string readInput;

        /// TODO: 
        /// --finish this to get age and favorite color
        /// --see Program: the class name is returned, but i can't get the name to be returned
        do
        {
            Console.WriteLine("\nPlease enter your name: ");
            readInput = Console.ReadLine();
            string userInput = (readInput ?? string.Empty).Trim();

            if (userInput != string.Empty)
            {
                person.Name = userInput;
            }
        } while (person.Name == "UNKNOWN");

        return person;

    }
}

