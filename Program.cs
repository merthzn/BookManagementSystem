using System;
using System.Collections.Generic;
class Book
{
    public string Title = "";
    public string Author = "";
    public int PageCount;
    public double Price;
    public Book()
    {
        Title="Default Book";
        Author="Default Author";
        PageCount=0;
        Price=0.0;
    }

    public Book(string title, string author, int pageCount, double price)
    {
        Title=title;
        Author=author;
        PageCount=pageCount;
        Price=price;

    }

     public void ApplyDiscount(double discountRate)
    {
        Price*=(100-discountRate)/100;
    }

     public void DisplayInfo()
    {
        Console.WriteLine($"Title: {Title}, Author: {Author}, Pages: {PageCount}, Price: {Price:F2}");
    }
}




class Program
{
    static void Main()
    {
        Book book1 = new Book();
          
        Book book2 = new Book("Harry Potter", "J.K. Rowling", 350, 250);
        book2.ApplyDiscount(20);
        Console.WriteLine("--- Book 1 -----");
        book1.DisplayInfo();
        Console.WriteLine("-------------------");
        Console.WriteLine("--- Book 2 -----");
        book2.DisplayInfo();
        Console.WriteLine("-------------------");
        List<Book> books = new List<Book>();
        books.Add(book1);
        books.Add(book2);
        books.Add(new Book("Lord of the Rings", "Tolkien", 500, 400));

        Book maxPriceBook = books[0];
        foreach (Book book in books)
        {
            if(book.Price > maxPriceBook.Price)
            {
                maxPriceBook = book;
            }
        }
        Console.WriteLine("----Most expesive book----");
        maxPriceBook.DisplayInfo();
        Console.WriteLine("-------------------");
    }
 
}
