using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FootwearApp.Tables;

namespace FootwearApp
{
    public class InferenceResult
    {
        public RuleTable Rule { get; set; } = new RuleTable();
        public List<string> MatchedFacts { get; set; } = new List<string>();
    }

    public class InferenceEngine
    {
        public List<InferenceResult> Evaluate(IEnumerable<RuleTable> rules, HashSet<string> activeFacts)
        {
            var results = new List<InferenceResult>();

            foreach (var rule in rules.OrderByDescending(r => r.priority).ThenBy(r => r.id))
            {
                if (string.IsNullOrWhiteSpace(rule.condition_expr))
                    continue;

                if (EvaluateCondition(rule.condition_expr, activeFacts, out var usedFacts))
                {
                    results.Add(new InferenceResult
                    {
                        Rule = rule,
                        MatchedFacts = usedFacts
                    });
                }
            }

            return results;
        }

        private bool EvaluateCondition(string expression, HashSet<string> activeFacts, out List<string> matchedFacts)
        {
            matchedFacts = new List<string>();
            try
            {
                var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                var tokens = Regex.Matches(expression, @"\(|\)|[a-zA-Z_][a-zA-Z0-9_]*")
                                  .Select(m => m.Value)
                                  .ToList();

                int pos = 0;

                bool ParseOr()
                {
                    bool left = ParseAnd();
                    while (pos < tokens.Count && tokens[pos].Equals("OR", StringComparison.OrdinalIgnoreCase))
                    {
                        pos++;
                        bool right = ParseAnd();
                        left = left || right;
                    }
                    return left;
                }

                bool ParseAnd()
                {
                    bool left = ParseNot();
                    while (pos < tokens.Count && tokens[pos].Equals("AND", StringComparison.OrdinalIgnoreCase))
                    {
                        pos++;
                        bool right = ParseNot();
                        left = left && right;
                    }
                    return left;
                }

                bool ParseNot()
                {
                    if (pos < tokens.Count && tokens[pos].Equals("NOT", StringComparison.OrdinalIgnoreCase))
                    {
                        pos++;
                        return !ParseNot();
                    }
                    return ParsePrimary();
                }

                bool ParsePrimary()
                {
                    if (pos >= tokens.Count) return false;

                    string tok = tokens[pos];
                    if (tok == "(")
                    {
                        pos++;
                        bool inner = ParseOr();
                        if (pos < tokens.Count && tokens[pos] == ")")
                            pos++;
                        return inner;
                    }

                    pos++;
                    bool hasFact = activeFacts.Contains(tok);
                    if (hasFact) found.Add(tok);
                    return hasFact;
                }

                bool result = ParseOr();
                if (result)
                    matchedFacts = found.ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка розбору правила '{expression}': {ex.Message}");
                return false;
            }
        }
    }
}