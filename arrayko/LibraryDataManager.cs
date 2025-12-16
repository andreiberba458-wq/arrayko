using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

// 1. The Book Data Structure (accessible globally)
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsAvailable { get; set; }

    public string AvailabilityStatus => IsAvailable ? "Available" : "BORROWED";
}

// The Static Class to hold the shared data
public static class LibraryDataManager
{
    // CORRECTED: Public property name is now LibraryCatalog (Capital L)
    public static List<Book> LibraryCatalog { get; private set; }

    // Static constructor to initialize the list when the program starts
    static LibraryDataManager()
    {
        LibraryCatalog = new List<Book>();
        InitializeData();
    }

    private static void InitializeData()
    {
        
        LibraryCatalog.Add(new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "1984", Author = "George Orwell", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Moby Dick", Author = "Herman Melville", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Pride and Prejudice", Author = "Jane Austen", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Fahrenheit 451", Author = "Ray Bradbury", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "One Hundred Years of Solitude", Author = "Gabriel Garcia Marquez", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Chronicles of Narnia", Author = "C.S. Lewis", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "The Catcher in the Rye", Author = "J.D. Salinger", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Dune", Author = "Frank Herbert", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Brave New World", Author = "Aldous Huxley", IsAvailable = false });

        LibraryCatalog.Add(new Book { Title = "Sapiens: A Brief History of Humankind", Author = "Yuval Noah Harari", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Immortal Life of Henrietta Lacks", Author = "Rebecca Skloot", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Educated: A Memoir", Author = "Tara Westover", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Thinking, Fast and Slow", Author = "Daniel Kahneman", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "In Cold Blood", Author = "Truman Capote", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Into the Wild", Author = "Jon Krakauer", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "A Brief History of Time", Author = "Stephen Hawking", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Cosmos", Author = "Carl Sagan", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The 7 Habits of Highly Effective People", Author = "Stephen Covey", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Between the World and Me", Author = "Ta-Nehisi Coates", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Freakonomics", Author = "Steven Levitt & Stephen Dubner", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Power of Habit", Author = "Charles Duhigg", IsAvailable = true });

        LibraryCatalog.Add(new Book { Title = "Principia Mathematica", Author = "Alfred North Whitehead & Bertrand Russell", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "The Elements", Author = "Euclid", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Gödel, Escher, Bach: An Eternal Golden Braid", Author = "Douglas Hofstadter", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "What is Mathematics?", Author = "Richard Courant & Herbert Robbins", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "A Mathematician's Apology", Author = "G.H. Hardy", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Road to Reality: A Complete Guide to the Laws of the Universe", Author = "Roger Penrose", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Chaos: Making a New Science", Author = "James Gleick", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Fermat's Last Theorem", Author = "Simon Singh", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Linear Algebra Done Right", Author = "Sheldon Axler", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Calculus", Author = "Michael Spivak", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen et al.", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Logicomix: An Epic Search for Truth", Author = "Apostolos Doxiadis & Christos Papadimitriou", IsAvailable = true });

        LibraryCatalog.Add(new Book { Title = "The Origin of Species", Author = "Charles Darwin", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "A Short History of Nearly Everything", Author = "Bill Bryson", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Silent Spring", Author = "Rachel Carson", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Selfish Gene", Author = "Richard Dawkins", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Pale Blue Dot: A Vision of the Human Future in Space", Author = "Carl Sagan", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Structure of Scientific Revolutions", Author = "Thomas S. Kuhn", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Genome: The Autobiography of a Species in 23 Chapters", Author = "Matt Ridley", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Guns, Germs, and Steel", Author = "Jared Diamond", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Surely You're Joking, Mr. Feynman!", Author = "Richard Feynman", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Demon-Haunted World: Science as a Candle in the Dark", Author = "Carl Sagan", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "The Double Helix", Author = "James D. Watson", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Fabric of the Cosmos", Author = "Brian Greene", IsAvailable = true });

        LibraryCatalog.Add(new Book { Title = "A People's History of the United States", Author = "Howard Zinn", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "The Decline and Fall of the Roman Empire", Author = "Edward Gibbon", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Guns, Germs, and Steel", Author = "Jared Diamond", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Guns of August", Author = "Barbara W. Tuchman", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Team of Rivals: The Political Genius of Abraham Lincoln", Author = "Doris Kearns Goodwin", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "1776", Author = "David McCullough", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The History of the Peloponnesian War", Author = "Thucydides", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Rubicon: The Last Years of the Roman Republic", Author = "Tom Holland", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Destiny of the Republic", Author = "Candice Millard", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Orientalism", Author = "Edward Said", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Silent Spring", Author = "Rachel Carson", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Second World War", Author = "Antony Beevor", IsAvailable = true });

        LibraryCatalog.Add(new Book { Title = "The Chicago Manual of Style", Author = "University of Chicago Press", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Qualitative Inquiry and Research Design", Author = "John W. Creswell", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Research Design: Qualitative, Quantitative, and Mixed Methods Approaches", Author = "John W. Creswell", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "The Craft of Research", Author = "Wayne C. Booth, Gregory G. Colomb, and Joseph M. Williams", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "How to Write a Lot: A Practical Guide to Productive Academic Writing", Author = "Paul Silvia", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Doing Survey Research: A Guide to Quantitative Methods", Author = "Peter H. Rossi", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Experimental and Quasi-Experimental Designs for Research", Author = "Donald T. Campbell and Julian C. Stanley", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Grounded Theory: A Practical Guide", Author = "Kathy Charmaz", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Writing Your Journal Article in Twelve Weeks: A Guide to Academic Publishing Success", Author = "Wendy Laura Belcher", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Statistics for Dummies", Author = "Deborah Rumsey", IsAvailable = true });
        LibraryCatalog.Add(new Book { Title = "Research Methods in the Social Sciences", Author = "Various (Textbook)", IsAvailable = false });
        LibraryCatalog.Add(new Book { Title = "Publication Manual of the American Psychological Association (APA)", Author = "American Psychological Association", IsAvailable = true });
    }
}