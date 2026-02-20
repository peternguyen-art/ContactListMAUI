namespace ContactListMAUI;

public partial class ContactPage : ContentPage
{
	public List<ContactGroup> Contacts = new List<ContactGroup>();
	public ContactPage()
	{
		InitializeComponent();

		Contacts.Add(new ContactGroup("A", new List<Contact>
		{
			new Contact { Name = "Alice",Image = "pic1", Email = "alice@gmail.com", Phone="123-456-7890", Description = "Friend from school" },
			new Contact { Name = "Adam", Image = "pic2",Email = "adam@gmail.com", Phone="234-567-8901", Description = "Colleague at work" },
			new Contact { Name = "Amber",Image = "pic1", Email = "amber@gmail.com", Phone="345-678-9012", Description = "Yuri on ice" },
			new Contact { Name = "Alysha", Image = "pic3", Email = "alysha@gmail.com", Phone="456-789-0123", Description = "Gold medal" },
			new Contact { Name = "Angela", Image = "pic4", Email = "angela@hotmail.com", Phone="567-890-1234", Description = "Book club mem, ber" }
		}));		 	
		Contacts.Add(new ContactGroup("B", new List<Contact>
		{
			new Contact { Name = "Bob", Image = "pic4", Email = "bob@hotmail.com", Phone="678-901-2345", Description = "Cousin" },
			new Contact { Name = "Barbara", Image = "pic3", Email = "barb@gmail.com", Phone="789-012-3456", Description = "Work friend" },
			new Contact { Name = "Bill", Image = "pic2", Email = "bjoel@gmail.com", Phone="890-123-4567", Description = "Piano Man" },
			new Contact { Name = "Bueckers", Image = "pic3", Email = "pbueckers@hotmail.com", Phone="901-234-5678", Description = "Basketball player" },
			new Contact { Name = "Bi", Image = "pic4", Email = "nqha@gmail.com", Phone="012-345-6789", Description = "Lil sis" }
		}));

		Contacts.Add(new ContactGroup("C", new List<Contact>
		{
			new Contact{Name = "Caitlin", Image = "pic1", Email = "cc@gmail.com", Phone="123-456-7890", Description = "The MVP" },
			new Contact{Name = "Caitlyn", Image = "pic3", Email = "ckiramman@gmail.com", Phone="234-567-8901", Description = "Decorated Leader of house Kiramman" },
			new Contact{Name = "Claire", Image = "pic1", Email = "clairo@gmail.com", Phone="345-678-9012", Description = "Immunity" },
			new Contact{Name = "Creed", Image = "pic2", Email = "creed@gmail.com", Phone = "456-798-1011", Description = "One Last Breath"},
			new Contact{Name = "Coraline",Image = "pic3",  Email = "cait@gmail.com", Phone = "567-890-1234", Description = "Sewing store"}
		}));

		Contacts.Add(new ContactGroup("D", new List<Contact>
		{
			new Contact{Name = "David", Image = "pic4", Email = "dave@gmail.com", Phone="678-901-2345", Description = "Buster" },
			new Contact{Name = "Dannielle", Image = "pic4", Email = "dannielle@gmail.com", Phone="789-012-3456", Description = "New Jeans" },
			new Contact{Name = "Dominos", Image = "pic1", Email = "dominos@gmail.com", Phone="890-123-4567", Description = "Pizza place" },
			new Contact{Name = "DingDong", Image = "pic2", Email = "dingdong@inc.com,", Phone="901-234-5678", Description = "Doorbell" },
			new Contact{Name = "Dear", Image = "pic3", Email = "pbueckers@gmail.com", Phone="012-345-6789", Description = "Dear" }
		}));

		Contacts.Add(new ContactGroup("E", new List<Contact>
		{
			new Contact{Name = "Emily", Image = "pic2", Email = "emily@gmail.com", Phone="123-456-7890", Description = "When does her visa runs out" },
			new Contact{Name = "Ethics Prof", Image = "pic1", Email = "ethics@mail.uc.edu", Phone="234-567-8901", Description = "Ethics professor" },
			new Contact{Name = "Ennet", Image = "pic4", Email = "ennet@mai.uc.edu", Phone="345-678-9012", Description = "Batminton dude" },
			new Contact{Name = "Eli", Image = "pic4", Email = "eli@gmail.com", Phone="456-789-0123", Description = "Come back to me Eli" },
			new Contact{Name = "Ekko", Image = "pic3", Email = "ekko@mail.uc.edu", Phone="567-890-1234", Description = "Time traveler" }
		}));

		LvContacts.ItemsSource = Contacts;
    }

	private void LvContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		var selectedContact = e.CurrentSelection.FirstOrDefault() as Contact;
		if (selectedContact == null) return;
		Navigation.PushAsync(new ContactDetailsPage(selectedContact));
		((CollectionView)sender).SelectedItem = null;
    }
}