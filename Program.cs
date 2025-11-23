using Project2;

User user = new User();

var user_1=new User();
var user_2 =new User();
PersonUser personuser = new PersonUser();
CompanyUser companyuser = new CompanyUser();

user_1.Name = "";
user_1.Email = "gamma.2000@hotmailcom";
user_1.PhoneNumber = "0798767876";

var permlist = new List<Permissions>
{ 
    new Permissions { Name = "Read" },
    new Permissions { Name = "Write" },
    new Permissions { Name = "Edit" },
    new Permissions { Name = "Delete" },
    new Permissions { Name = "boo" },
};



Console.WriteLine("User permissions:");
for (int i = 0; i < 3 && i < permlist.Count; i++)
{
    personuser.AddPermission(permlist[i]);
}

// LAST 2 → CompanyUser
for (int i = permlist.Count - 2; i < permlist.Count; i++)
{
    companyuser.AddPermission(permlist[i]);
}
Console.WriteLine("PersonUser permissions:");
foreach (var p in personuser.permlist) // or personUser.Permission if that's your property
{
    Console.WriteLine($"- {p.Name}");
}

Console.WriteLine();

Console.WriteLine("CompanyUser permissions:");
foreach (var p in companyuser.permlist) // or companyUser.Permission
{
    Console.WriteLine($"- {p.Name}");
}

