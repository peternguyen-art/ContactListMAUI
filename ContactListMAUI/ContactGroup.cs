using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactListMAUI
{
    public class ContactGroup : List<Contact>
    {
        public string FirstLetter { get; set; }

        public ContactGroup(string name, List<Contact> contacts) : base(contacts)
        {
            FirstLetter = name;
        }
    }
}
