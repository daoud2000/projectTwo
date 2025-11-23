using Microsoft.VisualBasic;
using System.Reflection.Metadata.Ecma335;

namespace Project2
{
    public class PersonUser : User
    {
        public DateTime Birthdate { get; set; }
        public TimeSpan Age(DateTime date)
        { return (Birthdate.Date - date.Date); }
        public Statusenum Status { get; set; }

        public enum Statusenum
        {
            Married,
            Single
        }
        public List<Permissions> permlist = new List<Permissions>();


        public void AddPermission(List<Permissions> permission)
        {
            foreach (var p in permission)
                permlist.Add(p);
        }
        public void AddPermission(Permissions permission)
        {
            permlist.Add(permission);
        }
        public void RemovePermission(Permissions permission)
        {
            permlist.Remove(permission);
        }


        


        public enum PermEnum

        {
            NotHold,
            OnHold
        }
        public void HoldPermission(Permissions permission)
        {
            permission.PermStatus = PermEnum.OnHold;
        }
        public string ShowInfo()
        {

            return ($"{Birthdate} {Status} {Name} {Email} {SinglePerm} {Age} {Id} {PhoneNumber}");

        }
        public List<Permissions> SearchByNameOrStatus(string permission, PermEnum? status)
        {

            var search = permlist.Where(x => !string.IsNullOrEmpty(permission) ? x.Name.Trim().ToLower().Contains(permission) : true && (status.HasValue ? x.PermStatus == status : true)).ToList();
            return search;


        }
    }
    
}
