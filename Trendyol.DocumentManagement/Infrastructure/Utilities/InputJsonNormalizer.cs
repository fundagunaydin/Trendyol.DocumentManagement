using System.Text.RegularExpressions;

namespace Trendyol.DocumentManagement.Infrastructure.Utilities
{
    public static partial class InputJsonNormalizer
    {
        [GeneratedRegex(@"(?<=\{|,)\s*metadata\s*:", RegexOptions.IgnoreCase)]
        private static partial Regex MetadataRegex();

        [GeneratedRegex(@"(?<=\{|,)\s*policies\s*:", RegexOptions.IgnoreCase)]
        private static partial Regex PoliciesRegex();

        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            input = MetadataRegex().Replace(input, @"""metadata"":");
            input = PoliciesRegex().Replace(input, @"""policies"":");

            return input;
        }
    }
}
