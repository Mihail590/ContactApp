
public class SqlitePaginationEfStorage : SqliteEfStorage, IPaginationStorage
{
    public SqlitePaginationEfStorage(SqliteDbContext context) : base(context)
    {

    }

    public Contact GetContactById(int id)
    {
        return base.context.Contacts.Find(id);
    }

    public (List<Contact>, int TotalCount) GetContacts(int PageNumber, int PageSize)
    {
        int total = context.Contacts.Count();
        List<Contact> contacts = base.context.Contacts
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToList();
        return (contacts, total);
    }
}