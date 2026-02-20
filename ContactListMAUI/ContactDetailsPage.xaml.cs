namespace ContactListMAUI;

public partial class ContactDetailsPage : ContentPage
{
	public ContactDetailsPage(Contact person)
	{
		InitializeComponent();
		
		LblName.Text = person.Name;
		ImgContact.Source = person.Image;
        LblEmail.Text = person.Email;
		LblPhone.Text = person.Phone;
		LblDes.Text = person.Description;

    }
}