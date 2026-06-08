using System;
using System.Collections.Generic;
public class Book
{
    public int Id;                                       // database primary key (0 = not yet saved)
    public List<string> Authors = new List<string>();
    public string Title;
    public string Publisher;
    public int PublicationYear;

    public string PrintOneBook()
    { // To print one book. Join the author list into a readable string.
        string authortxt = string.Join(", ", Authors);
        return $"Book:\n Authors: {authortxt}\n Title: {Title}\n Publisher: {Publisher}\n PublicationYear: {PublicationYear}";
    }

}


