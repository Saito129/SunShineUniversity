using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SunShineUniversity.Application.DTOs;
using SunShineUniversity.Application.Interfaces;
using SunShineUniversity.Domain.Rules;

namespace SunShineUniversity.Application.Services
{
    /// <summary>
    /// Registration Rule Engine demonstrating Runtime Polymorphism.
    /// Iterates over polymorphic collections of RegistrationRule instances and aggregates validations.
    /// </summary>
    public class RegistrationRuleEngine : IRegistrationRuleEngine
    {
        private readonly IEnumerable<RegistrationRule> _rules;

        public RegistrationRuleEngine(IEnumerable<RegistrationRule> rules)
        {
            _rules = rules;
        }

        public async Task<RegistrationValidationSummary> EvaluateRulesAsync(RegistrationContext context)
        {
            var summary = new RegistrationValidationSummary();
            summary.TotalCreditsCalculated = context.SelectedOfferings.Sum(o => o.Course?.Credits ?? 0);

            // Execute rules in order of priority (Polymorphic invocation)
            foreach (var rule in _rules.OrderBy(r => r.Priority))
            {
                var result = await rule.ValidateAsync(context);
                summary.Results.Add(result);

                // Early exit on blocking priority failure if hold exists or window closed
                if (!result.IsValid && (result.ErrorCode == "REGISTRATION_CLOSED" || result.ErrorCode == "ACTIVE_HOLD_EXISTS"))
                {
                    break;
                }
            }

            return summary;
        }
    }
}
