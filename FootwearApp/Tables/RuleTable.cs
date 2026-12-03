namespace FootwearApp.Tables
{
    public class RuleTable
    {
        public int id { get; set; }
        public string condition_expr { get; set; } = "";
        public string conclusion { get; set; } = "";
        public int priority { get; set; } = 1;

        public RuleTable() { }

        public RuleTable(int id, string conditionExpr, string conclusion, int priority = 1)
        {
            this.id = id;
            this.condition_expr = conditionExpr;
            this.conclusion = conclusion;
            this.priority = priority;
        }
    }
}