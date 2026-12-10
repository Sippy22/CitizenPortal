using System.Net;
using System.Text.RegularExpressions;

namespace MsunduziCitizenPortal.Services
{
    /// <summary>
    /// Checks applied to every piece of AI text before it is shown on a page.
    /// AI models can invent phone numbers, and their text can contain HTML,
    /// so AI output is never trusted as-is.
    /// </summary>
    public static class AiOutputSafety
    {
        /// <summary>Shown wherever an AI-written phone number was removed.</summary>
        public const string RemovedNumberText = "[number removed - see the official contacts below]";

        // South African phone numbers in the usual formats:
        // 033 392 2000, (033) 392-2000, 0333922000, 0800 123 456, 08000 12345, +27 33 392 2000
        private static readonly Regex PhoneNumber = new(
            @"(?<!\d)(?:(?:\+27[\s-]?\d{2}|\(0\d{2}\)|0\d{2,3})[\s-]?\d{3}[\s-]?\d{3,4}|0\d{4}[\s-]?\d{5})(?!\d)",
            RegexOptions.Compiled);

        private static readonly Regex Bold = new(@"\*\*(.+?)\*\*", RegexOptions.Compiled);

        /// <summary>
        /// Makes one line of AI text safe to put inside HTML:
        /// removes phone numbers, escapes any HTML, then turns **bold** into &lt;strong&gt;.
        /// </summary>
        public static string ToSafeHtml(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var withoutNumbers = PhoneNumber.Replace(text, RemovedNumberText);
            var encoded = WebUtility.HtmlEncode(withoutNumbers);
            return Bold.Replace(encoded, "<strong>$1</strong>");
        }

        /// <summary>For plain-text output (Razor escapes it on the page): removes phone numbers only.</summary>
        public static string RemovePhoneNumbers(string? text) =>
            string.IsNullOrEmpty(text) ? string.Empty : PhoneNumber.Replace(text, RemovedNumberText);

        /// <summary>Rules added to every prompt, so the model doesn't invent contact details.</summary>
        public const string PromptRules =
            "Important rules:\n" +
            "- Do not include phone numbers, street addresses, office names, email addresses or exact fees. " +
            "Tell the reader to confirm these on the official website of the organisation instead.\n" +
            "- Do not claim to speak for Msunduzi Municipality or any government department.\n" +
            "- If you are not sure about a requirement, say so and suggest who to ask.\n";
    }
}
