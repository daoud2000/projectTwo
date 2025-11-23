using System.Security;

namespace Project2
{
    public class User
    {
        public int Id { get; private set; }

        private string _Name;
        public string Name { get {
                return _Name; } set
            { if (string.IsNullOrEmpty(value)) _Name = "invalid name"; else _Name = value; } 

         }
        private string _PhoneNumber;
        public string PhoneNumber { get
            {
                return _PhoneNumber;
            } set { 
                    if (value.Length == 10) { _PhoneNumber = value; } else _PhoneNumber = "invalid number";
            ; } }
        private string? _Email;
        public string Email { get { 
                return _Email; }

            set { if (value.Contains('@') && value.Contains('.'))
                { _Email = value; } else _Email = "invalid email"; } 
        
        
        }
        public List<Permissions> Permission { get; set; }
        
        public Permissions SinglePerm { get; set; }
        public User()
        {
            Id = helper.getnextid();
            Permission = new List<Permissions>();
        }

        

       












    }
    
    

    


}
