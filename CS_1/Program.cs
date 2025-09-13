// See https://aka.ms/new-console-template for more information

public class Stats
{
    public Stats(string name, int age, float strength, float agility, float IQ)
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
            if ((value > 0))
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
}

public class People
{
    
    
    
}


public class Tiger : Stats
{
    public Tiger(string name, int age, float strength, float agility, float IQ)
    : base(name, age, strength, agility, IQ)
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
    
}