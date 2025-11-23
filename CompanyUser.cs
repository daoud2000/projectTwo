using System.Security.Cryptography.X509Certificates;

namespace Project2
{
    public class CompanyUser : User
    {
        public string UnifiedNumber { get; set; }

        private bool _IsExpired { get; set; }
        public DateTime ExpiarDate { get; set; }




        public bool IsExpired
        {
            get { return _IsExpired; }

            set
            {
                if (ExpiarDate.Date < DateTime.Now.Date)
                {
                    _IsExpired = true;
                }
                else _IsExpired = false;
            }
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
            permission.PermStatuss = PermEnum.OnHold;

        }
        public string ShowInfo()
        {
            return $"{UnifiedNumber}, {Id}, {Name} ,{PhoneNumber}, {Email}, {SinglePerm}, {IsExpired}, {ExpiarDate}";



        }
    }
}

