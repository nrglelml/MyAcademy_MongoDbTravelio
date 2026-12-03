using FluentValidation;

namespace Travel.Web.Validations.Common
{
    public static class LocalizedFieldRules
    {
        public static IRuleBuilderOptions<T, Dictionary<string, string>> RequiredTurkish<T>(
            this IRuleBuilder<T, Dictionary<string, string>> rule, string message)
            => rule.Must(d => d != null && d.TryGetValue("tr", out var v) && !string.IsNullOrWhiteSpace(v))
                   .WithMessage(message);

        public static IRuleBuilderOptions<T, Dictionary<string, string>> MaxLengthEach<T>(
            this IRuleBuilder<T, Dictionary<string, string>> rule, int max, string message)
            => rule.Must(d => d == null || d.Values.All(v => (v ?? "").Length <= max))
                   .WithMessage(message);
    }
}
