

namespace Project2
{
    public class Permissions : User

    {

        public  CompanyUser. PermEnum PermStatuss { get; set; }
        public PersonUser.PermEnum PermStatus { get; set; }
        public override string ToString()
        {
            return $"{Name} ({PermStatus})";
        }







        public string Showinfo()
        {
            return $"{Id}";
        }

    }
}
