namespace FootwearApp.Tables
{
    public class UserTable
    {
        public int id { get; set; }
        public string login { get; set; } = "";
        public string password { get; set; } = "";
        public string role { get; set; } = "user"; 

        public UserTable() { }

        public UserTable(int id, string login, string password, string role)
        {
            this.id = id;
            this.login = login;
            this.password = password;
            this.role = role;
        }
    }
}