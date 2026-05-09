using System;
using System.Collections.Generic;

namespace EVCS.Services.Stripe
{
    /// <summary>
    /// Helpers for converting a decimal money amount into the smallest currency
    /// unit expected by the Stripe API. Stripe accepts amounts as integers in
    /// the currency's minor unit, but several currencies (notably VND, JPY,
    /// KRW) have no fractional unit and must be sent as the whole-number
    /// amount without multiplying by 100.
    ///
    /// See https://docs.stripe.com/currencies#zero-decimal for the full list.
    /// </summary>
    public static class StripeAmountConverter
    {
        // Currencies that have no decimal subunit. Stripe expects the amount
        // to be the whole-number value of the currency rather than the value
        // multiplied by 100.
        private static readonly HashSet<string> ZeroDecimalCurrencies =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "BIF", "CLP", "DJF", "GNF", "JPY", "KMF", "KRW", "MGA",
                "PYG", "RWF", "UGX", "VND", "VUV", "XAF", "XOF", "XPF"
            };

        public static bool IsZeroDecimal(string currency)
        {
            if (string.IsNullOrWhiteSpace(currency)) return false;
            return ZeroDecimalCurrencies.Contains(currency.Trim());
        }

        /// <summary>
        /// Converts a decimal amount in the given ISO currency code into the
        /// integer value Stripe expects in its API.
        /// </summary>
        public static long ToMinorUnits(decimal amount, string currency)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be non-negative.");

            if (IsZeroDecimal(currency))
            {
                // Zero-decimal currencies: the amount is already in the
                // smallest unit (e.g. 1 VND == 1 đồng).
                return (long)Math.Round(amount, MidpointRounding.AwayFromZero);
            }

            // Standard two-decimal currencies (USD, EUR, ...).
            return (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        }
    }
}
