using System.Text.RegularExpressions;

namespace Vineforce
{
    public partial class EmailValidator
    {
        #region IsDisposableEmail
        /// <summary>
        /// Validate whether the domain of your email address is disposable or not.
        /// </summary>
        /// <param name="Email">Enter your email address</param>
        /// <returns>Bool</returns>
        public bool IsDisposableEmail(string Email)
        {
            if (string.IsNullOrWhiteSpace(Email) || !IsValidEmail(Email))
            {
                throw new ArgumentException("The provided email address is invalid.", nameof(Email));
            }

            int atIndex = Email.LastIndexOf('@');
            ReadOnlySpan<char> domain = Email.AsSpan(atIndex + 1);
            var lookup = DisposableEmailDomains.DisposableDomains.GetAlternateLookup<ReadOnlySpan<char>>();

            if (lookup.Contains(domain))
            {
                return true;
            }

            int dotIndex = domain.IndexOf('.');
            while (dotIndex >= 0)
            {
                domain = domain.Slice(dotIndex + 1);
                if (!domain.Contains('.'))
                {
                    break;
                }

                if (lookup.Contains(domain))
                {
                    return true;
                }

                dotIndex = domain.IndexOf('.');
            }

            return false;
        }

        /// <summary>
        /// Validate the email entered by user.
        /// </summary>
        /// <param name="email">Enter your email address</param>
        /// <returns>Bool</returns>
        private static bool IsValidEmail(string email) => EmailRegex().IsMatch(email);

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        private static partial Regex EmailRegex();
        #endregion
    }
}
