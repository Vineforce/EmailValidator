using System.Collections.Frozen;

namespace Vineforce
{
    public class DisposableEmailDomains
    {
        private const string ResourceName = "Vineforce.disposable_domains.txt";

        /// <summary>
        /// Read-only set of known disposable email domains (case-insensitive).
        /// </summary>
        public static FrozenSet<string> DisposableDomains { get; } = LoadDomains();

        /// <summary>
        /// List of disposabledEmail
        /// </summary>
        [Obsolete("Use DisposableDomains instead.")]
        public static FrozenSet<string> DisposabledEmail => DisposableDomains;

        private static FrozenSet<string> LoadDomains()
        {
            using Stream stream = typeof(DisposableEmailDomains).Assembly.GetManifestResourceStream(ResourceName)
                ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' was not found.");
            using StreamReader reader = new(stream);

            List<string> domains = [];
            while (reader.ReadLine() is { } line)
            {
                string trimmed = line.Trim();
                if (trimmed.Length > 0 && !trimmed.StartsWith('#'))
                {
                    domains.Add(trimmed);
                }
            }

            return domains.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
        }
    }
}
