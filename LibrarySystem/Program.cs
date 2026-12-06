
 Book b1 = new Book(); //+totalBooks = 1
 Book b2 = new Book("C# Fundamentals","J.W Arthur",5); //+totalBooks = 2
 Book b3 = new Book(); //+totalBooks = 3

EBook ebook1 = new EBook(); //+totalBooks = 4
//Console.WriteLine(ebook1.Title); //- The ebook1 inherite the Title From Book() -Success!
EBook ebook2 = new EBook("C# in Depth","M.K",3); //+totalBooks = 5


b1.Copies = 2;
b1.Title = "C# OOP"; 
b1.Author = "Destofosky";

ebook1.Title = "C# in Depth2";

b1.showTotal(); //3-books & 2-ebook

b1.Borrow();
b1.Borrow();
b1.Borrow();

ebook1.Download();








class Book
{
    private int _copies; //No One In public should Know Amount Of Inital copies

    protected static int TotalBooks = 0; //No One Outside The Book & EBook Should Edit Total Amount Of Books

    public void showTotal()
    {
        Console.WriteLine($"Total Books: {TotalBooks}");
    }
    
    public int Copies 
    {
        get {return _copies;}
        set{if (value >= 0) _copies = value;}
    }


    public string Title  { get; set; } //Any One Can use Title to Edit The book's Title;
    public string Author { get; set; } 

    public Book()
    {
        Title = "Unknown";
        TotalBooks++;
    }

    public Book(string title, string author, int copies)
    {
       Title = title;
       Author =  author;

       Copies = copies;

       TotalBooks++;
    }

    public void Borrow()
    {
        if (Copies > 0 ) {
        Copies --;
        Console.WriteLine($"Borrowed '{Title}'. Copies Left:{Copies}");
        }

        else if (Copies <= 0)
        {
        Console.WriteLine($"No Copies Left of '{Title}'");
        }
    
    }
    public void Return()
    {
        Copies ++;
        Console.WriteLine($"Returned '{Title}'. Copies Left:{Copies}");
    }
    
    /*
    public void Borrow()
    {
        if (_copies > 0 ) _copies --;

        else if (_copies <= 0)
        {
        Console.WriteLine("No Copies Left");
        }
    
    }
    public void Return()
    {
        _copies ++;
    }
    */

    
   
}




class EBook : Book
{
    public double FileSizeMB {get; set;}
    public void Download()
    {
        Console.WriteLine($"Downloading File '{Title}'...  SIZE({FileSizeMB})");
    }

    public EBook() : base() 
    {  } // Book();

    public EBook(string title, string author, int copies) : base()
    { }//Book(string title, string author, int copies)



}



