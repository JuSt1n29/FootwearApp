namespace FootwearApp.Tables
{
    public class FactTable
    {
        public int id { get; set; }
        public string var_name { get; set; } = "";
        public string category { get; set; } = "";
        public string description { get; set; } = "";

        public FactTable() { }

        public FactTable(int id, string varName, string category, string description)
        {
            this.id = id;
            this.var_name = varName;
            this.category = category;
            this.description = description;
        }
    }
}