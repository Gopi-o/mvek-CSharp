namespace PhoneBookMvc.Models;

public class Contact
{
    private static int _nextId = 1;
    public string Id { get; set; } = (_nextId++).ToString();
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";

    public string GetDisplay()
    {
        return $"Данный контакт с именем {Name} и с телефоном {Phone}";
    }
}