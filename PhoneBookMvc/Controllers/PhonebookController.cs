using Microsoft.AspNetCore.Mvc;
using PhoneBookMvc.Models;

namespace PhoneBookMvc.Controllers;

public class PhonebookController : Controller
{
    private static readonly Dictionary<string, Contact> Contacts = new();
    
    public PhonebookController()
    {
        // Добавляем несколько контактов при первом обращении
        if (Contacts.Count == 0)
        {
            var contact1 = new Contact { Phone = "+79161234567", Name = "Иван Иванов" };
            var contact2 = new Contact { Phone = "+74951234567", Name = "Петр Петров" };
            var contact3 = new Contact { Phone = "+79031112233", Name = "Мария Сидорова" };
            
            Contacts[contact1.Id] = contact1;
            Contacts[contact2.Id] = contact2;
            Contacts[contact3.Id] = contact3;
        }
    }
    
    //Get 
    [Route("Phonebook/Index")]
    public IActionResult Index()
    {
        var contactList = Contacts.Values.ToList();
        return View(contactList);
    }
    
    [Route("Phonebook/Create")]
    public IActionResult Create()
    {
        return View();
    }
    
    //Post
    [HttpPost("Phonebook/Create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Contact contact)
    {
        if (ModelState.IsValid)
        {
            if (string.IsNullOrEmpty(contact.Id))
            {
                contact.Id = Guid.NewGuid().ToString();
            }
            
            Contacts[contact.Id] = contact;
            return RedirectToAction(nameof(Index));
        }
        return View(contact);
    }
    
    
}