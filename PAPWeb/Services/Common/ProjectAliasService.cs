using Slugify;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PAP.Web.Services.Common
{
    public sealed partial class ProjectAliasService : IProjectAliasService
    {
        private static readonly string[] Adjectives =
        [
            "klar", "still", "rasch", "hell", "wild", "treu", "klug", "leise",
            "stark", "kuehn", "fein", "tapfer", "sicher", "sanft", "frostig", "neblig",
            "sonnig", "mutig", "flink", "ruhig", "edel", "fern", "wach", "frisch",
            "bunt", "ernst", "frei", "weich", "fest", "zart", "weise", "kuhl"
        ];

        private static readonly string[] Nouns =
        [
            "luchs", "otter", "falke", "biber", "rabe", "fink", "hirsch", "dachs",
        "fuchs", "eule", "kranich", "wolf", "milan", "reiher", "storch", "taucher",
        "stern", "quarz", "fjord", "hafen", "pfad", "wald", "strom", "ufer",
        "mond", "tau", "funke", "fels", "hain", "bogen", "anker", "grat"
        ];

        private static readonly HashSet<string> GermanStopWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "der", "die", "das", "und", "oder", "fuer", "für", "mit", "von", "im", "in",
            "am", "an", "zu", "zur", "zum", "des", "den", "dem", "ein", "eine", "einer",
            "einem", "einen", "eines", "auf", "aus", "bei", "nach", "ueber", "über", "unter"
        };

        private readonly SlugHelper _slugHelper = new(new SlugHelperConfiguration
        {
            CollapseDashes = true,
            ForceLowerCase = false,
            StringReplacements = new Dictionary<string, string>
            {
                [" "] = "-",
                ["_"] = "-",
                ["ä"] = "ae",
                ["ö"] = "oe",
                ["ü"] = "ue",
                ["ß"] = "ss",
                ["Ä"] = "Ae",
                ["Ö"] = "Oe",
                ["Ü"] = "Ue"
            }
        });

        public string CreatePetName(string projectId, bool includeSuffix = true)
        {
            if (string.IsNullOrWhiteSpace(projectId))
                throw new ArgumentException("The Project ID cannot be empty.", nameof(projectId));

            var normalized = NormalizeProjectId(projectId);
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));

            var adjective = Adjectives[hash[0] % Adjectives.Length];
            var noun = Nouns[hash[1] % Nouns.Length];

            if (!includeSuffix)
                return $"{adjective}-{noun}";

            var suffix = ToBase32(hash.AsSpan(2, 3));
            return $"{adjective}-{noun}-{suffix}";
        }

        public string CreateDisplayName(string projectId, bool includeSuffix = true)
        {
            var petName = CreatePetName(projectId, includeSuffix);
            var parts = petName.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length < 2)
                return petName;

            var adjective = Capitalize(parts[0]);
            var noun = Capitalize(parts[1]);

            if (!includeSuffix || parts.Length < 3)
                return $"{adjective} {noun}";

            return $"{adjective} {noun} ({parts[2]})";
        }

        public string CreateShortCode(string projectId, int length = 6)
        {
            if (string.IsNullOrWhiteSpace(projectId))
                throw new ArgumentException("The Project ID cannot be empty.", nameof(projectId));

            if (length is < 4 or > 12)
                throw new ArgumentOutOfRangeException(nameof(length), "Length must be between 4 and 12.");

            var normalized = NormalizeProjectId(projectId);
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
            var code = ToBase32(hash);

            return code[..length];
        }

        public string CreateAcronymFromTitle(string title, string? uniqueId = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("The title cannot be left blank.", nameof(title));

            var slug = _slugHelper.GenerateSlug(title);

            var tokens = slug
                .Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(t => t.Any(char.IsLetterOrDigit))
                .Where(t => !GermanStopWords.Contains(t))
                .ToArray();

            if (tokens.Length == 0)
            {
                tokens = [.. slug
                    .Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(t => t.Any(char.IsLetterOrDigit))];
            }

            var acronym = string.Concat(tokens.Select(GetFirstLetterOrDigit)).ToUpperInvariant();

            acronym = acronym.Length switch
            {
                0 => "PRJ",
                > 8 => acronym[..8],
                _ => acronym
            };

            if (!string.IsNullOrWhiteSpace(uniqueId))
            {
                var normalizedId = NormalizeProjectId(uniqueId);
                var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalizedId));
                var suffix = ToBase32(hash.AsSpan(0, 2));
                return $"{acronym}-{suffix}";
            }

            return acronym;
        }

        private static string NormalizeProjectId(string input)
        {
            var normalized = input.Trim().ToUpperInvariant();
            normalized = ProjectRegex().Replace(normalized, "");
            normalized = normalized.Replace('-', '_');
            return normalized;
        }

        private static char GetFirstLetterOrDigit(string token)
        {
            foreach (var ch in token)
            {
                if (char.IsLetterOrDigit(ch))
                    return ch;
            }

            return 'X';
        }

        private static string Capitalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return char.ToUpperInvariant(value[0]) + value[1..].ToLowerInvariant();
        }

        private static string ToBase32(ReadOnlySpan<byte> data)
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            var output = new StringBuilder();
            var buffer = 0;
            var bitsLeft = 0;

            foreach (var b in data)
            {
                buffer = (buffer << 8) | b;
                bitsLeft += 8;

                while (bitsLeft >= 5)
                {
                    output.Append(alphabet[(buffer >> (bitsLeft - 5)) & 31]);
                    bitsLeft -= 5;
                }
            }

            if (bitsLeft > 0)
            {
                output.Append(alphabet[(buffer << (5 - bitsLeft)) & 31]);
            }

            return output.ToString();
        }

        [GeneratedRegex(@"\s+")]
        private static partial Regex ProjectRegex();
    }
}
