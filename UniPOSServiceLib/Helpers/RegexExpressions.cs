#region

using System;
using System.Text.RegularExpressions;

#endregion

namespace UniPOSServiceLib.Helpers
{
    internal static partial class RegexExpressions
    {
        internal const string ReceiptDataSplitExpression = @"0[xX][0-9a-fA-F]{2}\^\^";

        internal static Regex ReceiptDataSplitRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return ReceiptDataSplitRegex();
#else
                return ReceiptDataSplitRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(ReceiptDataSplitExpression, RegexOptions.None, 1000)]
        private static partial Regex ReceiptDataSplitRegex();
#else
        private static readonly System.Lazy<Regex> ReceiptDataSplitRegex = new System.Lazy<Regex>(() => new Regex(ReceiptDataSplitExpression, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif
    }
}
