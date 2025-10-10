using Microsoft.AspNetCore.Mvc;
using TelBookAPI.Models;

namespace TelBookAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TelBookController : ControllerBase
{
    private static readonly Dictionary<string, Contact> Contacts = new();
    
    
    
    public TelBookController()
    {
        // Добавляем несколько контактов при первом обращении
        if (Contacts.Count == 0)
        {
            var contact1 = new PersonalContact { Tell = "+79161234567", Fullname = "Иван Иванов" };
            var contact2 = new BuisnessContact { Tell = "+74951234567", Fullname = "Петр Петров", Company = "ООО Ромашка" };
            var contact3 = new PersonalContact { Tell = "+79031112233", Fullname = "Мария Сидорова" };
            
            Contacts[contact1.Id] = contact1;
            Contacts[contact2.Id] = contact2;
            Contacts[contact3.Id] = contact3;
        }
    }
    [HttpPost]
    public IActionResult CreateContact([FromBody] CreateContactRequest request)
    {
        Contact contact = request.Type.ToLower() == "business"
            ? new BuisnessContact { Tell = request.PhoneNumber, Fullname = request.FullName, Company = request.Company ?? "" }
            : new PersonalContact { Tell = request.PhoneNumber, Fullname = request.FullName };
    
        Contacts[contact.Id] = contact;
        return Ok(new { id = contact.Id, display = contact.GetDisplay() });
    }

    [HttpGet]
    public IActionResult GetAllContacts()
    {
        return Ok(Contacts.Values.Select(c => new { id = c.Id, display = c.GetDisplay() }));
    }

    [HttpGet("{id}")]
    public IActionResult GetContactById(string id)
    {
        if (Contacts.TryGetValue(id, out var contact))
            return Ok(new { contact.Id, contact.Tell, contact.Fullname, display = contact.GetDisplay() });
        return NotFound();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateContact(string id, string phoneNumber, string fullName)
    {
        if (Contacts.TryGetValue(id, out var contact))
        {
            contact.Tell = phoneNumber;
            contact.Fullname = fullName;
            return Ok("Updated");
        }
        return NotFound();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteContact(string id)
    {
        if(Contacts.Remove(id))
            return Ok("Deleted");
        return NotFound();
    }
}