// Абстрактный класс LibraryItems
// Интерфейсы ISearchable метод Search
// Классы Book, Magazine, DVD
// Коллекцию элементов SEARCH - название книги и текст Я нашлась.


public interface ISearchable 
{
    bool Search(string name);
}
public abstract class LibraryItems : ISearchable
{
    public string Name { get; set; }
    public int Year { get; set; }

    protected LibraryItems(string name, int year)
    {
        Name = name;
        Year = year;
    }
    
    
    public abstract bool Search(string name);

    public virtual void Print()
    {
        Console.WriteLine($"Я нашел {Name} такого {Year} года");
    }
}   


public class Book : LibraryItems
{
    public Book(string name, int year)
        : base(name, year){}

    public override bool Search(string searchText)
    {
        return Name.ToLower().Contains(searchText.ToLower()) 
               || Year.ToString().ToLower().Contains(searchText.ToLower());
    }

    public override void Print()
    {
        Console.WriteLine($"Книга нашлась {Name} - {Year}");
    }
}

public class Magazine : LibraryItems, ISearchable
{
    public Magazine(string name, int year)
        : base(name, year) {}
    public override bool Search(string searchText)
    {
        
        return Name.ToLower().Contains(searchText.ToLower()) 
               || Year.ToString().ToLower().Contains(searchText.ToLower());
    }
    
    public override void Print()
    {
        Console.WriteLine($"Журнал нашелся {Name} - {Year}");
    }
}

public class DVD : LibraryItems, ISearchable
{
    public DVD(string name, int year)
        :  base(name, year) {}
    public override bool Search(string searchText)
    {
        return Name.ToLower().Contains(searchText.ToLower()) 
               || Year.ToString().ToLower().Contains(searchText.ToLower());
    }
    
    public override void Print()
    {
        Console.WriteLine($"ДВд нашлась {Name} - {Year}");
    }
}


class Program
{
    static void Main()
    {
        List<LibraryItems> library = new List<LibraryItems>
        {
            new Book("Война и мир", 1999),
            new Book("Преступление и наказание", 2000),
            new Magazine("BBs", 2001),
            new DVD("Диск звезды", 2002)
        };

        while (true)
        {
            Console.WriteLine("Что вы ищете");
            string input = Console.ReadLine();
            SearchAndPrint(library, input);
            
            Console.WriteLine("Что то еще ищещь:(да) / (0 - нет)");
            string input2 = Console.ReadLine();
            if (input2 == "0")
            {
                Console.WriteLine("Программа окончена");
                break;
            }
                
            
            
        }
        
    }
    
    static void SearchAndPrint(List<LibraryItems> library, string searchText)
    {
        foreach (var item in library)
        {
            if (item.Search(searchText))
                item.Print();
        }
    }
}










/*public class Tiger
{
    public Tiger(string name, int age, float strength, float agility, float IQ)
    {
        Name = name;
        Age = age;
        Strength = strength;
        Agility = agility;
        intelligence = IQ;
    }
  
    
    
    
    private int _age;
    private string _name;
    private float _strength;
    private float _agility;
    private float _intelligence;
    
    public int Age 
    {
        get => _age;
        set
        {
            if ((value > 0) && (value < 15))
                _age = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if ((value != null) && (value.Length > 0))
                _name = value;
        }
    }

    public float Strength
    {
        get => _strength;
        set => _strength = value;
    }

    public float Agility
    {
        get => _agility;
        set => _agility = value;
    }

    public float intelligence
    {
        get => _intelligence;
        set => _intelligence = value;
    }
    
}*/