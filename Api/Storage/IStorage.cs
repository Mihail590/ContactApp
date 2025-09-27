using Microsoft.AspNetCore.Mvc;

public interface IStorage
{
    List<Contact> GetContacts();
    Contact Add(Contact contact);
    bool Remove(int id);
    bool UpdateContacts([FromBody] ContactDto contactDto, int id);
    Contact GetById(int id);
}
