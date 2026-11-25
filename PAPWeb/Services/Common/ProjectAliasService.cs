// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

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

        public string CreatePetName(string projectId, bool includeReadableSuffix = true)
        {
            if (string.IsNullOrWhiteSpace(projectId))
                throw new ArgumentException("Project ID darf nicht leer sein.", nameof(projectId));

            var normalized = NormalizeProjectId(projectId);
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));

            var adjective = Adjectives[hash[0] % Adjectives.Length];
            var noun = Nouns[hash[1] % Nouns.Length];

            if (!includeReadableSuffix)
                return $"{adjective}-{noun}";

            var suffix = CreateReadableSuffix(normalized);
            return $"{adjective}-{noun}-{suffix}";
        }

        public string CreateDisplayName(string projectId, bool includeReadableSuffix = true)
        {
            var petName = CreatePetName(projectId, includeReadableSuffix);
            var parts = petName.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length < 2)
                return petName;

            var adjective = HumanizeWord(parts[0]);
            var noun = HumanizeWord(parts[1]);

            if (!includeReadableSuffix || parts.Length < 4)
                return $"{adjective} {noun}";

            var readableSuffix = $"{parts[2]}-{parts[3]}";
            return $"{adjective} {noun} ({readableSuffix})";
        }

        public string CreateShortCode(string projectId, int length = 6)
        {
            if (string.IsNullOrWhiteSpace(projectId))
                throw new ArgumentException("Project ID darf nicht leer sein.", nameof(projectId));

            if (length is < 4 or > 12)
                throw new ArgumentOutOfRangeException(nameof(length), "Length muss zwischen 4 und 12 liegen.");

            var normalized = NormalizeProjectId(projectId);
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
            var code = ToBase32(hash);

            return code[..length];
        }

        public string CreateAcronymFromTitle(string title, string? uniqueId = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Titel darf nicht leer sein.", nameof(title));

            var slug = _slugHelper.GenerateSlug(title);

            var tokens = slug
                .Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(t => t.Any(char.IsLetterOrDigit))
                .Where(t => !GermanStopWords.Contains(t))
                .ToArray();

            if (tokens.Length == 0)
            {
                tokens = slug
                    .Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(t => t.Any(char.IsLetterOrDigit))
                    .ToArray();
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
                var readableSuffix = CreateReadableSuffix(NormalizeProjectId(uniqueId))
                    .Replace("-", "", StringComparison.Ordinal);

                return $"{acronym}-{readableSuffix}";
            }

            return acronym;
        }

        private static string NormalizeProjectId(string input)
        {
            var normalized = input.Trim().ToUpperInvariant();
            normalized = NormalizedProjectIdRegex().Replace(normalized, "");
            normalized = normalized.Replace('-', '_');
            return normalized;
        }

        private static string CreateReadableSuffix(string projectId)
        {
            var match = ProjectIdRegex().Match(projectId);

            if (!match.Success)
            {
                var fallbackHash = SHA256.HashData(Encoding.UTF8.GetBytes(projectId));
                return ToBase32(fallbackHash.AsSpan(0, 2));
            }

            var year = match.Groups["year"].Value;
            var numberRaw = match.Groups["number"].Value;

            var yearShort = year[^2..];
            var number = int.Parse(numberRaw);

            return $"{yearShort}-{number}";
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

        private static string HumanizeWord(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return value switch
            {
                "praezise" => "Präzise",
                "zuverlaessig" => "Zuverlässig",
                "tragfaehig" => "Tragfähig",
                "frueh" => "Früh",
                "bruecke" => "Brücke",
                _ => char.ToUpperInvariant(value[0]) + value[1..].ToLowerInvariant()
            };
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

        [GeneratedRegex(@"^(?<prefix>[A-Z]+)_(?<number>\d+)_(?<year>\d{4})$")]
        private static partial Regex ProjectIdRegex();

        [GeneratedRegex(@"\s+")]
        private static partial Regex NormalizedProjectIdRegex();
    }
}
