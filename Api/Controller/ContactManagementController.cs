using Microsoft.AspNetCore.Mvc;

public class ContactManagementController : BaseController
{
    private readonly IPaginationStorage storage;

    public ContactManagementController(IPaginationStorage storage)
    {
        this.storage = storage;
    }

    [HttpPost("contacts")]
    public IActionResult Create([FromBody] Contact contact)
    {
        Contact res = storage.Add(contact);
        if (res != null) { return Ok(contact); }
        return Conflict("Контакт с указанным ID существует");
    }

    [HttpGet("contacts")]
    public ActionResult<List<Contact>> GetContacts()
    {
        return Ok(storage.GetContacts());
    }

    [HttpDelete("contacts/{id}")]
    public IActionResult Delete(int id)
    {
        bool res = storage.Remove(id);
        if (res) return NoContent();
        return BadRequest("Ошибка ID");
    }

    [HttpPut("contacts/{id}")]
    public IActionResult UpdateContacts([FromBody] ContactDto contactDto, int id)
    {
        bool res = storage.UpdateContacts(contactDto, id);
        if (res) return Ok();
        return Conflict("Контакт с указанным ID не нашелся");
    }

    [HttpGet("contacts/{id}")]
    public IActionResult GetContactById(int id)
    {
        if (id < 0) return BadRequest("Неверно указан ID");
        Contact res = storage.GetContactById(id);
        if (res == null) return NotFound("Контакт с заданным ID не найден");
        return Ok(res);
    }

    [HttpGet("contacts/page")]
    public IActionResult GetContacts(int PageNumber = 1, int PageSize = 5)
    {
        var (contacts, total) = storage.GetContacts(PageNumber, PageSize);

        var response = new
        {
            Contacts = contacts,
            TotalCount = total,
            CurrentPage = PageNumber,
            PageSize = PageSize
        };
        return Ok(response);
    }
}