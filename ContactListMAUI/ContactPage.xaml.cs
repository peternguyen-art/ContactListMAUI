namespace ContactListMAUI;

public partial class ContactPage : ContentPage
{
	public List<ContactGroup> Contacts = new List<ContactGroup>();
	public ContactPage()
	{
		InitializeComponent();

		Contacts.Add(new ContactGroup("A", new List<Contact>
		{
			new Contact { Name = "Alice", Email = "alice@gmail.com", Phone="123-456-7890", Description = "Friend from school" },
			new Contact { Name = "Adam", Email = "adam@gmail.com", Phone="234-567-8901", Description = "Colleague at work" },
			new Contact { Name = "Amanda", Email = "amanda@gmail.com", Phone="345-678-9012", Description = "Gym buddy" },
			new Contact { Name = "Alex", Email = "alex@gmail.com", Phone="456-789-0123", Description = "Neighbor" },
			new Contact { Name = "Angela", Email = "angela@hotmail.com", Phone="567-890-1234", Description = "Book club member" }

    }
}