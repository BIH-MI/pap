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
            "clear", "silent", "swift", "bright", "wild", "loyal", "clever", "quiet",
            "strong", "bold", "fine", "brave", "steady", "gentle", "frosty", "foggy",
            "sunny", "courageous", "quick", "calm", "noble", "distant", "alert", "fresh",
            "colorful", "serious", "free", "soft", "firm", "delicate", "wise", "cool",

            "sharp", "smooth", "rough", "warm", "cold", "hot", "chilly", "icy",
            "dusty", "dry", "wet", "noisy", "silent", "loud", "faint", "deep",
            "shallow", "vast", "narrow", "wide", "thick", "thin", "heavy", "light",

            "rapid", "slow", "eager", "lazy", "happy", "sad", "angry", "kind",
            "cruel", "friendly", "hostile", "bright", "dark", "dim", "glowing", "dull",

            "clean", "dirty", "pure", "rough", "smooth", "tough", "fragile", "solid",
            "liquid", "gaseous", "stable", "unstable", "simple", "complex", "rich", "poor",

            "modern", "ancient", "young", "old", "new", "used", "early", "late",
            "open", "closed", "full", "empty"
        ];

        private static readonly string[] Nouns =
        [
            "lynx", "otter", "falcon", "beaver", "raven", "finch", "deer", "badger",
            "fox", "owl", "crane", "wolf", "kite", "heron", "stork", "diver",

            "lion", "tiger", "leopard", "cheetah", "panther", "jaguar", "hyena", "wolf",
            "dog", "cat", "mouse", "rat", "squirrel", "rabbit", "hare", "bat",

            "bear", "panda", "koala", "kangaroo", "wallaby", "wombat", "platypus", "sloth",
            "monkey", "ape", "gorilla", "chimpanzee", "lemur", "weasel", "ferret", "marten",

            "horse", "donkey", "zebra", "camel", "llama", "alpaca", "buffalo", "bison",
            "goat", "sheep", "pig", "boar", "cow", "ox", "yak", "reindeer",

            "eagle", "hawk", "vulture", "sparrow", "robin", "crow", "magpie", "swallow",
            "parrot", "peacock", "penguin", "seagull", "albatross", "woodpecker", "duck", "goose",

            "shark", "whale", "dolphin", "seal", "walrus", "octopus", "squid", "crab",
            "lobster", "shrimp", "jellyfish", "starfish", "eel", "salmon", "trout", "pike"
        ];

        private static readonly HashSet<string> GermanStopWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "der", "die", "das", "und", "oder", "fuer", "für", "mit", "von", "im", "in",
            "am", "an", "zu", "zur", "zum", "des", "den", "dem", "ein", "eine", "einer",
            "einem", "einen", "eines", "auf", "aus", "bei", "nach", "ueber", "über", "unter",

            "a", "an", "the", "and", "or", "but", "if", "then", "else",
            "of", "to", "in", "on", "at", "by", "for", "with", "about",
            "against", "between", "into", "through", "during", "before", "after",
            "above", "below", "from", "up", "down", "out", "off", "over", "under",

            "again", "further", "once", "here", "there", "when", "where", "why", "how",

            "all", "any", "both", "each", "few", "more", "most", "other", "some", "such",
            "no", "nor", "not", "only", "own", "same", "so", "than", "too", "very",

            "can", "will", "just", "should", "now",

            "is", "am", "are", "was", "were", "be", "been", "being",
            "have", "has", "had", "having",
            "do", "does", "did", "doing",

            "i", "me", "my", "mine", "myself",
            "you", "your", "yours", "yourself", "yourselves",
            "he", "him", "his", "himself",
            "she", "her", "hers", "herself",
            "it", "its", "itself",
            "we", "us", "our", "ours", "ourselves",
            "they", "them", "their", "theirs", "themselves"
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
