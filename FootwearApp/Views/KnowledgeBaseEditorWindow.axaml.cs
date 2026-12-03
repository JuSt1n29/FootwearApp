using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FootwearApp.Repositories;
using FootwearApp.Tables;

namespace FootwearApp.Views
{
    public partial class KnowledgeBaseEditorWindow : Window
    {
        private readonly FactRep factRep = new FactRep();
        private readonly RuleRep ruleRep = new RuleRep();

        public KnowledgeBaseEditorWindow()
        {
            InitializeComponent();
            Opened += (_, _) =>
            {
                if (!Session.IsAdmin)
                {
                    Close();
                    return;
                }
                LoadAll();
            };
        }

        private void LoadAll()
        {
            FactsGrid.ItemsSource = null;
            FactsGrid.ItemsSource = factRep.GetAll().ToList();

            RulesGrid.ItemsSource = null;
            RulesGrid.ItemsSource = ruleRep.GetAll().ToList();
        }

        private void OnFactSelected(object? sender, SelectionChangedEventArgs e)
        {
            if (FactsGrid.SelectedItem is FactTable f)
            {
                FactIdBox.Text = f.id.ToString();
                FactVarBox.Text = f.var_name;
                FactCatBox.Text = f.category;
                FactDescBox.Text = f.description;
            }
        }

        private void OnAddFactClick(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FactVarBox.Text) || string.IsNullOrWhiteSpace(FactDescBox.Text)) return;
            var fact = new FactTable(0, FactVarBox.Text, FactCatBox.Text ?? "Загальне", FactDescBox.Text);
            if (factRep.Add(fact))
            {
                LoadAll();
                FactIdBox.Text = FactVarBox.Text = FactCatBox.Text = FactDescBox.Text = "";
            }
        }

        private void OnUpdateFactClick(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse(FactIdBox.Text, out int id) || id <= 0) return;
            var fact = new FactTable(id, FactVarBox.Text ?? "", FactCatBox.Text ?? "", FactDescBox.Text ?? "");
            if (factRep.Update(fact)) LoadAll();
        }

        private void OnDeleteFactClick(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse(FactIdBox.Text, out int id) || id <= 0) return;
            if (factRep.Delete(new FactTable { id = id }))
            {
                LoadAll();
                FactIdBox.Text = FactVarBox.Text = FactCatBox.Text = FactDescBox.Text = "";
            }
        }

        private void OnRuleSelected(object? sender, SelectionChangedEventArgs e)
        {
            if (RulesGrid.SelectedItem is RuleTable r)
            {
                RuleIdBox.Text = r.id.ToString();
                RuleCondBox.Text = r.condition_expr;
                RuleConcBox.Text = r.conclusion;
                RulePriorityBox.Text = r.priority.ToString();
            }
        }

        private void OnAddRuleClick(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RuleCondBox.Text) || string.IsNullOrWhiteSpace(RuleConcBox.Text)) return;
            int.TryParse(RulePriorityBox.Text, out int priority);
            var rule = new RuleTable(0, RuleCondBox.Text, RuleConcBox.Text, priority > 0 ? priority : 1);
            if (ruleRep.Add(rule))
            {
                LoadAll();
                RuleIdBox.Text = RuleCondBox.Text = RuleConcBox.Text = "";
                RulePriorityBox.Text = "1";
            }
        }

        private void OnUpdateRuleClick(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse(RuleIdBox.Text, out int id) || id <= 0) return;
            int.TryParse(RulePriorityBox.Text, out int priority);
            var rule = new RuleTable(id, RuleCondBox.Text ?? "", RuleConcBox.Text ?? "", priority > 0 ? priority : 1);
            if (ruleRep.Update(rule)) LoadAll();
        }

        private void OnDeleteRuleClick(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse(RuleIdBox.Text, out int id) || id <= 0) return;
            if (ruleRep.Delete(new RuleTable { id = id }))
            {
                LoadAll();
                RuleIdBox.Text = RuleCondBox.Text = RuleConcBox.Text = "";
            }
        }
    }
}