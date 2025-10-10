namespace TelBookAPI.Models;

public abstract class Contact
{
    private static int _nextId = 1;
    public string Id { get; set; } = (_nextId++).ToString();
    public string Tell { get; set; } = "";
    public string Fullname { get; set; } = "";
    
    public abstract string GetDisplay();
}

public class PersonalContact : Contact
{
    public override string GetDisplay()
    {
        return $"Личный контракт:  {Tell} - {Fullname}";
    }
}

public class BuisnessContact : Contact
{
    public string Company { get; set; } = "";
    public override string GetDisplay()
    {
        return $"Бизнес контракт:  {Tell} - {Fullname}";
    }
}