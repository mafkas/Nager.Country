using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace Nager.Country.UnitTest
{
    [TestClass]
    public class CurrencyTest
    {
        private ICurrency[] GetCurrencies()
        {
            var type = typeof(ICurrency);
            var currencyClasses = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => type.IsAssignableFrom(p) && !p.IsInterface);

            var currenies = new List<ICurrency>();
            foreach (var currencyClass in currencyClasses)
            {
                var currency = (ICurrency?)Activator.CreateInstance(currencyClass);
                if (currency is null)
                {
                    continue;
                }

                currenies.Add(currency);
            }

            return [.. currenies];
        }

        [TestMethod]
        public void CheckCurrencyIntegrityTest()
        {
            var currenies = this.GetCurrencies();

            //var items = currenies.Where(currency => currency.IsoCode is not null)
            //    .GroupBy(currency => currency.IsoCode)
            //    .Select(grouped => new { grouped.Key, Count = grouped.Count() })
            //    .Where(o => o.Count > 1);

            var detectDuplicateIsoCode = currenies
                .GroupBy(currency => currency.IsoCode)
                .Any(grouped => grouped.Count() > 1);

            Assert.IsFalse(detectDuplicateIsoCode, "detect duplicate IsoCode");

            var detectDuplicateNumericCode = currenies
                .GroupBy(currency => currency.NumericCode)
                .Any(grouped => grouped.Count() > 1);

            Assert.IsFalse(detectDuplicateNumericCode, "detect duplicate NumericCode");
        }

        [TestMethod]
        public void CompareCurrencyInfoWithNetFrameworkTest()
        {
            //Compare with https://en.wikipedia.org/wiki/Currency_symbol

            var currenies = this.GetCurrencies();

            var frameworkCurrencies = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .Select(ci => ci.Name).Distinct()
                .Select(id => new RegionInfo(id))
                .GroupBy(r => r.ISOCurrencySymbol)
                .Select(g => g.ToList())
                .Select(r => new
                {
                    FullObject = r,
                    r.First().ISOCurrencySymbol,
                    r.First().CurrencyEnglishName,
                    r.First().CurrencySymbol,
                }).ToList();

            var counter = 0;

            foreach (var frameworkCurrency in frameworkCurrencies)
            {
                var currency = currenies.SingleOrDefault(curreny => curreny.IsoCode == frameworkCurrency.ISOCurrencySymbol);
                if (currency is null)
                {
                    continue;
                }

                if (currency.Symbol != frameworkCurrency.CurrencySymbol)
                {
                    counter++;
                    Trace.WriteLine($"Detect currency distinction IsoCode:{currency.IsoCode} Symbol:{currency.Symbol} .net framework symbol:{frameworkCurrency.CurrencySymbol}");
                }
            }

            Trace.WriteLine($"Found {counter} distinctions");
        }

        [TestMethod]
        public void GetCurrencies_IncludingRetired_ContainsEveryCurrencyClass()
        {
            var expected = this.GetCurrencies()
                .Select(currency => currency.IsoCode)
                .OrderBy(isoCode => isoCode, StringComparer.Ordinal)
                .ToArray();

            var actual = CurrencyProvider.GetCurrencies(includeRetired: true)
                .Select(currency => currency.IsoCode)
                .ToArray();

            CollectionAssert.AreEqual(expected, actual, "Add new currencies to CurrencyProvider.CurrencyLookup");
        }

        [TestMethod]
        public void GetCurrencies_ExcludesExactlyTheObsoleteCurrencies()
        {
            var obsoleteIsoCodes = this.GetCurrencies()
                .Where(currency => currency.GetType().IsDefined(typeof(ObsoleteAttribute), inherit: false))
                .Select(currency => currency.IsoCode)
                .OrderBy(isoCode => isoCode, StringComparer.Ordinal)
                .ToArray();

            var retiredIsoCodes = CurrencyProvider.GetCurrencies(includeRetired: true)
                .Where(CurrencyProvider.IsRetired)
                .Select(currency => currency.IsoCode)
                .ToArray();

            CollectionAssert.AreEqual(obsoleteIsoCodes, retiredIsoCodes);
            Assert.IsFalse(CurrencyProvider.GetCurrencies().Any(CurrencyProvider.IsRetired));
            Assert.AreEqual(
                CurrencyProvider.GetCurrencies(includeRetired: true).Count() - retiredIsoCodes.Length,
                CurrencyProvider.GetCurrencies().Count());
        }

        [TestMethod]
        public void GetCurrencies_IsOrderedByIsoCode()
        {
            var isoCodes = CurrencyProvider.GetCurrencies().Select(currency => currency.IsoCode).ToArray();

            CollectionAssert.AreEqual(isoCodes.OrderBy(isoCode => isoCode, StringComparer.Ordinal).ToArray(), isoCodes);
        }

        [TestMethod]
        [DataRow("EUR", "EUR")]
        [DataRow("eur", "EUR")]
        [DataRow(" usd ", "USD")]
        [DataRow("BGN", "BGN")]
        [DataRow("HRK", "HRK")]
        public void TryGetCurrency_KnownCode_ReturnsCurrency(string isoCode, string expectedIsoCode)
        {
            var found = CurrencyProvider.TryGetCurrency(isoCode, out var currency);

            Assert.IsTrue(found);
            Assert.AreEqual(expectedIsoCode, currency.IsoCode);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow("XXZ")]
        [DataRow(null)]
        public void TryGetCurrency_UnknownCode_ReturnsFalse(string? isoCode)
        {
            var found = CurrencyProvider.TryGetCurrency(isoCode!, out var currency);

            Assert.IsFalse(found);
            Assert.IsNull(currency);
        }

        [TestMethod]
        [DataRow("978", "EUR")]
        [DataRow("840", "USD")]
        [DataRow("8", "ALL")]
        [DataRow("008", "ALL")]
        [DataRow("975", "BGN")]
        public void TryGetCurrencyByNumericCode_KnownCode_ReturnsCurrency(string numericCode, string expectedIsoCode)
        {
            var found = CurrencyProvider.TryGetCurrencyByNumericCode(numericCode, out var currency);

            Assert.IsTrue(found);
            Assert.AreEqual(expectedIsoCode, currency.IsoCode);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("999999")]
        [DataRow(null)]
        public void TryGetCurrencyByNumericCode_UnknownCode_ReturnsFalse(string? numericCode)
        {
            var found = CurrencyProvider.TryGetCurrencyByNumericCode(numericCode!, out var currency);

            Assert.IsFalse(found);
            Assert.IsNull(currency);
        }

        [TestMethod]
        public void IsRetired_ReturnsTrueOnlyForRetiredCurrencies()
        {
#pragma warning disable CS0618 // Retired currency used on purpose
            Assert.IsTrue(CurrencyProvider.IsRetired(CurrencyProvider.Bgn));
#pragma warning restore CS0618
            Assert.IsFalse(CurrencyProvider.IsRetired(CurrencyProvider.Eur));
        }
    }
}
