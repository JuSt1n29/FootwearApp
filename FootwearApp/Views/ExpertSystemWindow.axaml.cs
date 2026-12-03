using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using FootwearApp.Repositories;
using FootwearApp.Tables;

namespace FootwearApp.Views
{
    public partial class ExpertSystemWindow : Window
    {
        private readonly FactRep factRep = new FactRep();
        private readonly RuleRep ruleRep = new RuleRep();
        private readonly InferenceEngine engine = new InferenceEngine();

        private List<FactTable> allFacts = new List<FactTable>();
        private readonly Dictionary<string, ToggleButton> factControls = new Dictionary<string, ToggleButton>();

        private static readonly string[] SingleChoiceCategories =
        {
            "Бюджет",
            "Форм-фактор"
        };

        public ExpertSystemWindow()
        {
            InitializeComponent();
            Opened += (_, _) => BuildSurveyFromDatabase();
        }

        private static bool IsSingleChoice(string category) =>
            SingleChoiceCategories.Any(k => category.Contains(k, StringComparison.OrdinalIgnoreCase));

        private void BuildSurveyFromDatabase()
        {
            QuestionsHost.Children.Clear();
            factControls.Clear();

            allFacts = factRep.GetAll().ToList();
            var grouped = allFacts.GroupBy(f => f.category);

            foreach (var group in grouped)
            {
                bool single = IsSingleChoice(group.Key);

                QuestionsHost.Children.Add(new TextBlock
                {
                    Text = group.Key,
                    FontWeight = FontWeight.Bold,
                    FontSize = 13,
                    Margin = new Thickness(0, 6, 0, 2)
                });

                if (single)
                {
                    string groupName = "grp_" + group.Key;
                    foreach (var fact in group)
                    {
                        var rb = new RadioButton
                        {
                            Content = fact.description,
                            Tag = fact.var_name,
                            GroupName = groupName,
                            Margin = new Thickness(8, 1, 0, 1)
                        };
                        factControls[fact.var_name] = rb;
                        QuestionsHost.Children.Add(rb);
                    }
                }
                else
                {
                    foreach (var fact in group)
                    {
                        var cb = new CheckBox
                        {
                            Content = fact.description,
                            Tag = fact.var_name,
                            Margin = new Thickness(8, 1, 0, 1)
                        };
                        factControls[fact.var_name] = cb;
                        QuestionsHost.Children.Add(cb);
                    }
                }
            }
        }

        private void OnAnalyzeClick(object? sender, RoutedEventArgs e)
        {
            var activeFacts = new HashSet<string>(
                factControls.Where(kv => kv.Value.IsChecked == true).Select(kv => kv.Key),
                StringComparer.OrdinalIgnoreCase);

            if (activeFacts.Count == 0)
            {
                ResultsText.Text = "Оберіть хоча б одне завдання для комп'ютера ліворуч (наприклад, «Навчання» або «Сучасні 3D-ігри»).";
                return;
            }

            // Якщо бюджет не обрано явно — за замовчуванням вважаємо оптимальний середній бюджет,
            // щоб система завжди могла дати повноцінну рекомендацію
            if (!activeFacts.Contains("budget_low") && !activeFacts.Contains("budget_mid") && !activeFacts.Contains("budget_high"))
            {
                activeFacts.Add("budget_mid");
            }

            var rules = ruleRep.GetAll().ToList();
            var conclusions = engine.Evaluate(rules, activeFacts);

            if (conclusions.Count == 0)
            {
                ResultsText.Text = "Для обраної комбінації завдань поки немає правила у базі знань. Оберіть основне призначення комп'ютера.";
                return;
            }

            var ordered = conclusions
                .OrderByDescending(c => c.Rule.priority)
                .ThenByDescending(c => c.MatchedFacts.Count)
                .ToList();

            var warnings = ordered
                .Where(c => c.Rule.conclusion.StartsWith("Попередження", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var recommendations = ordered.Except(warnings).ToList();

            var sb = new StringBuilder();

            if (warnings.Count > 0)
            {
                sb.AppendLine("⚠️ ОБМЕЖЕННЯ ТА ПОПЕРЕДЖЕННЯ:");
                foreach (var w in warnings)
                    sb.AppendLine($"• {w.Rule.conclusion}");
                sb.AppendLine();
            }

            if (recommendations.Count > 0)
            {
                sb.AppendLine("💻 РЕКОМЕНДОВАНА КОНФІГУРАЦІЯ ПК:");
                int idx = 1;
                foreach (var item in recommendations)
                {
                    sb.AppendLine($"\n{idx}. {item.Rule.conclusion}");
                    idx++;
                }
            }

            ResultsText.Text = sb.ToString().Trim();
        }

        private void OnClearClick(object? sender, RoutedEventArgs e)
        {
            BuildSurveyFromDatabase();
            ResultsText.Text = "Оберіть ваші завдання та бюджет ліворуч, а система підбере потрібні комплектуючі.";
        }
    }
}