using Nager.Country.Currencies;
using System;
using System.Collections.Generic;
using System.Linq;

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif

namespace Nager.Country
{
    /// <summary>
    /// Provides static access to all supported ISO 4217 currency instances.
    /// Each currency is represented as a reusable, immutable object identified by its ISO code.
    /// </summary>
    public static class CurrencyProvider
    {
        /// <summary>
        /// AED currency
        /// </summary>
        public static readonly ICurrency Aed = new AedCurrency();
        /// <summary>
        /// AFN currency
        /// </summary>
        public static readonly ICurrency Afn = new AfnCurrency();
        /// <summary>
        /// ALL currency
        /// </summary>
        public static readonly ICurrency All = new AllCurrency();
        /// <summary>
        /// AMD currency
        /// </summary>
        public static readonly ICurrency Amd = new AmdCurrency();
        /// <summary>
        /// AOA currency
        /// </summary>
        public static readonly ICurrency Aoa = new AoaCurrency();
        /// <summary>
        /// ARS currency
        /// </summary>
        public static readonly ICurrency Ars = new ArsCurrency();
        /// <summary>
        /// AUD currency
        /// </summary>
        public static readonly ICurrency Aud = new AudCurrency();
        /// <summary>
        /// AWG currency
        /// </summary>
        public static readonly ICurrency Awg = new AwgCurrency();
        /// <summary>
        /// AZN currency
        /// </summary>
        public static readonly ICurrency Azn = new AznCurrency();
        /// <summary>
        /// BAM currency
        /// </summary>
        public static readonly ICurrency Bam = new BamCurrency();
        /// <summary>
        /// BBD currency
        /// </summary>
        public static readonly ICurrency Bbd = new BbdCurrency();
        /// <summary>
        /// BDT currency
        /// </summary>
        public static readonly ICurrency Bdt = new BdtCurrency();
        /// <summary>
        /// BGN currency
        /// </summary>
        [Obsolete("Bulgaria adopted the euro on 1 January 2026. Use CurrencyProvider.Eur instead.")]
        public static readonly ICurrency Bgn = new BgnCurrency();
        /// <summary>
        /// BHD currency
        /// </summary>
        public static readonly ICurrency Bhd = new BhdCurrency();
        /// <summary>
        /// BIF currency
        /// </summary>
        public static readonly ICurrency Bif = new BifCurrency();
        /// <summary>
        /// BMD currency
        /// </summary>
        public static readonly ICurrency Bmd = new BmdCurrency();
        /// <summary>
        /// BND currency
        /// </summary>
        public static readonly ICurrency Bnd = new BndCurrency();
        /// <summary>
        /// BOB currency
        /// </summary>
        public static readonly ICurrency Bob = new BobCurrency();
        /// <summary>
        /// BOV currency
        /// </summary>
        public static readonly ICurrency Bov = new BovCurrency();
        /// <summary>
        /// BRL currency
        /// </summary>
        public static readonly ICurrency Brl = new BrlCurrency();
        /// <summary>
        /// BSD currency
        /// </summary>
        public static readonly ICurrency Bsd = new BsdCurrency();
        /// <summary>
        /// BTN currency
        /// </summary>
        public static readonly ICurrency Btn = new BtnCurrency();
        /// <summary>
        /// BWP currency
        /// </summary>
        public static readonly ICurrency Bwp = new BwpCurrency();
        /// <summary>
        /// BYN currency
        /// </summary>
        public static readonly ICurrency Byn = new BynCurrency();
        /// <summary>
        /// BZD currency
        /// </summary>
        public static readonly ICurrency Bzd = new BzdCurrency();
        /// <summary>
        /// CAD currency
        /// </summary>
        public static readonly ICurrency Cad = new CadCurrency();
        /// <summary>
        /// CDF currency
        /// </summary>
        public static readonly ICurrency Cdf = new CdfCurrency();
        /// <summary>
        /// CHF currency
        /// </summary>
        public static readonly ICurrency Chf = new ChfCurrency();
        /// <summary>
        /// CLP currency
        /// </summary>
        public static readonly ICurrency Clp = new ClpCurrency();
        /// <summary>
        /// CNY currency
        /// </summary>
        public static readonly ICurrency Cny = new CnyCurrency();
        /// <summary>
        /// COP currency
        /// </summary>
        public static readonly ICurrency Cop = new CopCurrency();
        /// <summary>
        /// CRC currency
        /// </summary>
        public static readonly ICurrency Crc = new CrcCurrency();
        /// <summary>
        /// CUC currency
        /// </summary>
        [Obsolete("Withdrawn on 1 January 2021 as part of the Cuban currency unification. Use CurrencyProvider.Cup instead.")]
        public static readonly ICurrency Cuc = new CucCurrency();
        /// <summary>
        /// CUP currency
        /// </summary>
        public static readonly ICurrency Cup = new CupCurrency();
        /// <summary>
        /// CVE currency
        /// </summary>
        public static readonly ICurrency Cve = new CveCurrency();
        /// <summary>
        /// CZK currency
        /// </summary>
        public static readonly ICurrency Czk = new CzkCurrency();
        /// <summary>
        /// DJF currency
        /// </summary>
        public static readonly ICurrency Djf = new DjfCurrency();
        /// <summary>
        /// DKK currency
        /// </summary>
        public static readonly ICurrency Dkk = new DkkCurrency();
        /// <summary>
        /// DOP currency
        /// </summary>
        public static readonly ICurrency Dop = new DopCurrency();
        /// <summary>
        /// DZD currency
        /// </summary>
        public static readonly ICurrency Dzd = new DzdCurrency();
        /// <summary>
        /// EGP currency
        /// </summary>
        public static readonly ICurrency Egp = new EgpCurrency();
        /// <summary>
        /// ERN currency
        /// </summary>
        public static readonly ICurrency Ern = new ErnCurrency();
        /// <summary>
        /// ETB currency
        /// </summary>
        public static readonly ICurrency Etb = new EtbCurrency();
        /// <summary>
        /// EUR currency
        /// </summary>
        public static readonly ICurrency Eur = new EurCurrency();
        /// <summary>
        /// FJD currency
        /// </summary>
        public static readonly ICurrency Fjd = new FjdCurrency();
        /// <summary>
        /// FKP currency
        /// </summary>
        public static readonly ICurrency Fkp = new FkpCurrency();
        /// <summary>
        /// GBP currency
        /// </summary>
        public static readonly ICurrency Gbp = new GbpCurrency();
        /// <summary>
        /// GEL currency
        /// </summary>
        public static readonly ICurrency Gel = new GelCurrency();
        /// <summary>
        /// GHS currency
        /// </summary>
        public static readonly ICurrency Ghs = new GhsCurrency();
        /// <summary>
        /// GIP currency
        /// </summary>
        public static readonly ICurrency Gip = new GipCurrency();
        /// <summary>
        /// GMD currency
        /// </summary>
        public static readonly ICurrency Gmd = new GmdCurrency();
        /// <summary>
        /// GNF currency
        /// </summary>
        public static readonly ICurrency Gnf = new GnfCurrency();
        /// <summary>
        /// GTQ currency
        /// </summary>
        public static readonly ICurrency Gtq = new GtqCurrency();
        /// <summary>
        /// GYD currency
        /// </summary>
        public static readonly ICurrency Gyd = new GydCurrency();
        /// <summary>
        /// HKD currency
        /// </summary>
        public static readonly ICurrency Hkd = new HkdCurrency();
        /// <summary>
        /// HNL currency
        /// </summary>
        public static readonly ICurrency Hnl = new HnlCurrency();
        /// <summary>
        /// HRK currency
        /// </summary>
        [Obsolete("Croatia adopted the euro on 1 January 2023. Use CurrencyProvider.Eur instead.")]
        public static readonly ICurrency Hrk = new HrkCurrency();
        /// <summary>
        /// HTG currency
        /// </summary>
        public static readonly ICurrency Htg = new HtgCurrency();
        /// <summary>
        /// HUF currency
        /// </summary>
        public static readonly ICurrency Huf = new HufCurrency();
        /// <summary>
        /// IDR currency
        /// </summary>
        public static readonly ICurrency Idr = new IdrCurrency();
        /// <summary>
        /// ILS currency
        /// </summary>
        public static readonly ICurrency Ils = new IlsCurrency();
        /// <summary>
        /// INR currency
        /// </summary>
        public static readonly ICurrency Inr = new InrCurrency();
        /// <summary>
        /// IQD currency
        /// </summary>
        public static readonly ICurrency Iqd = new IqdCurrency();
        /// <summary>
        /// IRR currency
        /// </summary>
        public static readonly ICurrency Irr = new IrrCurrency();
        /// <summary>
        /// ISK currency
        /// </summary>
        public static readonly ICurrency Isk = new IskCurrency();
        /// <summary>
        /// JMD currency
        /// </summary>
        public static readonly ICurrency Jmd = new JmdCurrency();
        /// <summary>
        /// JOD currency
        /// </summary>
        public static readonly ICurrency Jod = new JodCurrency();
        /// <summary>
        /// JPY currency
        /// </summary>
        public static readonly ICurrency Jpy = new JpyCurrency();
        /// <summary>
        /// KES currency
        /// </summary>
        public static readonly ICurrency Kes = new KesCurrency();
        /// <summary>
        /// KGS currency
        /// </summary>
        public static readonly ICurrency Kgs = new KgsCurrency();
        /// <summary>
        /// KHR currency
        /// </summary>
        public static readonly ICurrency Khr = new KhrCurrency();
        /// <summary>
        /// KMF currency
        /// </summary>
        public static readonly ICurrency Kmf = new KmfCurrency();
        /// <summary>
        /// KPW currency
        /// </summary>
        public static readonly ICurrency Kpw = new KpwCurrency();
        /// <summary>
        /// KRW currency
        /// </summary>
        public static readonly ICurrency Krw = new KrwCurrency();
        /// <summary>
        /// KWD currency
        /// </summary>
        public static readonly ICurrency Kwd = new KwdCurrency();
        /// <summary>
        /// KYD currency
        /// </summary>
        public static readonly ICurrency Kyd = new KydCurrency();
        /// <summary>
        /// KZT currency
        /// </summary>
        public static readonly ICurrency Kzt = new KztCurrency();
        /// <summary>
        /// LAK currency
        /// </summary>
        public static readonly ICurrency Lak = new LakCurrency();
        /// <summary>
        /// LBP currency
        /// </summary>
        public static readonly ICurrency Lbp = new LbpCurrency();
        /// <summary>
        /// LKR currency
        /// </summary>
        public static readonly ICurrency Lkr = new LkrCurrency();
        /// <summary>
        /// LRD currency
        /// </summary>
        public static readonly ICurrency Lrd = new LrdCurrency();
        /// <summary>
        /// LSL currency
        /// </summary>
        public static readonly ICurrency Lsl = new LslCurrency();
        /// <summary>
        /// LYD currency
        /// </summary>
        public static readonly ICurrency Lyd = new LydCurrency();
        /// <summary>
        /// MAD currency
        /// </summary>
        public static readonly ICurrency Mad = new MadCurrency();
        /// <summary>
        /// MDL currency
        /// </summary>
        public static readonly ICurrency Mdl = new MdlCurrency();
        /// <summary>
        /// MGA currency
        /// </summary>
        public static readonly ICurrency Mga = new MgaCurrency();
        /// <summary>
        /// MKD currency
        /// </summary>
        public static readonly ICurrency Mkd = new MkdCurrency();
        /// <summary>
        /// MMK currency
        /// </summary>
        public static readonly ICurrency Mmk = new MmkCurrency();
        /// <summary>
        /// MNT currency
        /// </summary>
        public static readonly ICurrency Mnt = new MntCurrency();
        /// <summary>
        /// MOP currency
        /// </summary>
        public static readonly ICurrency Mop = new MopCurrency();
        /// <summary>
        /// MRO currency
        /// </summary>
        [Obsolete("Replaced by the Mauritanian ouguiya (MRU) on 1 January 2018. Use CurrencyProvider.Mru instead.")]
        public static readonly ICurrency Mro = new MroCurrency();
        /// <summary>
        /// MRU currency
        /// </summary>
        public static readonly ICurrency Mru = new MruCurrency();
        /// <summary>
        /// MUR currency
        /// </summary>
        public static readonly ICurrency Mur = new MurCurrency();
        /// <summary>
        /// MVR currency
        /// </summary>
        public static readonly ICurrency Mvr = new MvrCurrency();
        /// <summary>
        /// MWK currency
        /// </summary>
        public static readonly ICurrency Mwk = new MwkCurrency();
        /// <summary>
        /// MXN currency
        /// </summary>
        public static readonly ICurrency Mxn = new MxnCurrency();
        /// <summary>
        /// MYR currency
        /// </summary>
        public static readonly ICurrency Myr = new MyrCurrency();
        /// <summary>
        /// MZN currency
        /// </summary>
        public static readonly ICurrency Mzn = new MznCurrency();
        /// <summary>
        /// NAD currency
        /// </summary>
        public static readonly ICurrency Nad = new NadCurrency();
        /// <summary>
        /// NGN currency
        /// </summary>
        public static readonly ICurrency Ngn = new NgnCurrency();
        /// <summary>
        /// NIO currency
        /// </summary>
        public static readonly ICurrency Nio = new NioCurrency();
        /// <summary>
        /// NOK currency
        /// </summary>
        public static readonly ICurrency Nok = new NokCurrency();
        /// <summary>
        /// NPR currency
        /// </summary>
        public static readonly ICurrency Npr = new NprCurrency();
        /// <summary>
        /// NZD currency
        /// </summary>
        public static readonly ICurrency Nzd = new NzdCurrency();
        /// <summary>
        /// OMR currency
        /// </summary>
        public static readonly ICurrency Omr = new OmrCurrency();
        /// <summary>
        /// PAB currency
        /// </summary>
        public static readonly ICurrency Pab = new PabCurrency();
        /// <summary>
        /// PEN currency
        /// </summary>
        public static readonly ICurrency Pen = new PenCurrency();
        /// <summary>
        /// PGK currency
        /// </summary>
        public static readonly ICurrency Pgk = new PgkCurrency();
        /// <summary>
        /// PHP currency
        /// </summary>
        public static readonly ICurrency Php = new PhpCurrency();
        /// <summary>
        /// PKR currency
        /// </summary>
        public static readonly ICurrency Pkr = new PkrCurrency();
        /// <summary>
        /// PLN currency
        /// </summary>
        public static readonly ICurrency Pln = new PlnCurrency();
        /// <summary>
        /// PYG currency
        /// </summary>
        public static readonly ICurrency Pyg = new PygCurrency();
        /// <summary>
        /// QAR currency
        /// </summary>
        public static readonly ICurrency Qar = new QarCurrency();
        /// <summary>
        /// RON currency
        /// </summary>
        public static readonly ICurrency Ron = new RonCurrency();
        /// <summary>
        /// RSD currency
        /// </summary>
        public static readonly ICurrency Rsd = new RsdCurrency();
        /// <summary>
        /// RUB currency
        /// </summary>
        public static readonly ICurrency Rub = new RubCurrency();
        /// <summary>
        /// RWF currency
        /// </summary>
        public static readonly ICurrency Rwf = new RwfCurrency();
        /// <summary>
        /// SAR currency
        /// </summary>
        public static readonly ICurrency Sar = new SarCurrency();
        /// <summary>
        /// SBD currency
        /// </summary>
        public static readonly ICurrency Sbd = new SbdCurrency();
        /// <summary>
        /// SCR currency
        /// </summary>
        public static readonly ICurrency Scr = new ScrCurrency();
        /// <summary>
        /// SDG currency
        /// </summary>
        public static readonly ICurrency Sdg = new SdgCurrency();
        /// <summary>
        /// SEK currency
        /// </summary>
        public static readonly ICurrency Sek = new SekCurrency();
        /// <summary>
        /// SGD currency
        /// </summary>
        public static readonly ICurrency Sgd = new SgdCurrency();
        /// <summary>
        /// SHP currency
        /// </summary>
        public static readonly ICurrency Shp = new ShpCurrency();
        /// <summary>
        /// SLL currency
        /// </summary>
        [Obsolete("Replaced by the new Sierra Leonean leone (SLE) on 1 July 2022. Use CurrencyProvider.Sle instead.")]
        public static readonly ICurrency Sll = new SllCurrency();
        /// <summary>
        /// SLE currency
        /// </summary>
        public static readonly ICurrency Sle = new SleCurrency();
        /// <summary>
        /// SOS currency
        /// </summary>
        public static readonly ICurrency Sos = new SosCurrency();
        /// <summary>
        /// SRD currency
        /// </summary>
        public static readonly ICurrency Srd = new SrdCurrency();
        /// <summary>
        /// SSP currency
        /// </summary>
        public static readonly ICurrency Ssp = new SspCurrency();
        /// <summary>
        /// STD currency
        /// </summary>
        [Obsolete("Replaced by the new São Tomé and Príncipe dobra (STN) on 1 January 2018. Use CurrencyProvider.Stn instead.")]
        public static readonly ICurrency Std = new StdCurrency();
        /// <summary>
        /// STN currency
        /// </summary>
        public static readonly ICurrency Stn = new StnCurrency();
        /// <summary>
        /// SVC currency
        /// </summary>
        public static readonly ICurrency Svc = new SvcCurrency();
        /// <summary>
        /// SYP currency
        /// </summary>
        public static readonly ICurrency Syp = new SypCurrency();
        /// <summary>
        /// SZL currency
        /// </summary>
        public static readonly ICurrency Szl = new SzlCurrency();
        /// <summary>
        /// THB currency
        /// </summary>
        public static readonly ICurrency Thb = new ThbCurrency();
        /// <summary>
        /// TJS currency
        /// </summary>
        public static readonly ICurrency Tjs = new TjsCurrency();
        /// <summary>
        /// TMT currency
        /// </summary>
        public static readonly ICurrency Tmt = new TmtCurrency();
        /// <summary>
        /// TND currency
        /// </summary>
        public static readonly ICurrency Tnd = new TndCurrency();
        /// <summary>
        /// TOP currency
        /// </summary>
        public static readonly ICurrency Top = new TopCurrency();
        /// <summary>
        /// TRY currency
        /// </summary>
        public static readonly ICurrency Try = new TryCurrency();
        /// <summary>
        /// TTD currency
        /// </summary>
        public static readonly ICurrency Ttd = new TtdCurrency();
        /// <summary>
        /// TWD currency
        /// </summary>
        public static readonly ICurrency Twd = new TwdCurrency();
        /// <summary>
        /// TZS currency
        /// </summary>
        public static readonly ICurrency Tzs = new TzsCurrency();
        /// <summary>
        /// UAH currency
        /// </summary>
        public static readonly ICurrency Uah = new UahCurrency();
        /// <summary>
        /// UGX currency
        /// </summary>
        public static readonly ICurrency Ugx = new UgxCurrency();
        /// <summary>
        /// USD currency
        /// </summary>
        public static readonly ICurrency Usd = new UsdCurrency();
        /// <summary>
        /// UYU currency
        /// </summary>
        public static readonly ICurrency Uyu = new UyuCurrency();
        /// <summary>
        /// UZS currency
        /// </summary>
        public static readonly ICurrency Uzs = new UzsCurrency();
        /// <summary>
        /// VEF currency
        /// </summary>
        [Obsolete("Replaced by the Venezuelan bolívar soberano (VES) on 20 August 2018. Use CurrencyProvider.Ves instead.")]
        public static readonly ICurrency Vef = new VefCurrency();
        /// <summary>
        /// VES currency
        /// </summary>
        public static readonly ICurrency Ves = new VesCurrency();
        /// <summary>
        /// VND currency
        /// </summary>
        public static readonly ICurrency Vnd = new VndCurrency();
        /// <summary>
        /// VUV currency
        /// </summary>
        public static readonly ICurrency Vuv = new VuvCurrency();
        /// <summary>
        /// WST currency
        /// </summary>
        public static readonly ICurrency Wst = new WstCurrency();
        /// <summary>
        /// XAF currency
        /// </summary>
        public static readonly ICurrency Xaf = new XafCurrency();
        /// <summary>
        /// XCD currency
        /// </summary>
        public static readonly ICurrency Xcd = new XcdCurrency();
        /// <summary>
        /// XCG currency
        /// </summary>
        public static readonly ICurrency Xcg = new XcgCurrency();
        /// <summary>
        /// XDR currency
        /// </summary>
        public static readonly ICurrency Xdr = new XdrCurrency();
        /// <summary>
        /// XOF currency
        /// </summary>
        public static readonly ICurrency Xof = new XofCurrency();
        /// <summary>
        /// XPF currency
        /// </summary>
        public static readonly ICurrency Xpf = new XpfCurrency();
        /// <summary>
        /// YER currency
        /// </summary>
        public static readonly ICurrency Yer = new YerCurrency();
        /// <summary>
        /// ZAR currency
        /// </summary>
        public static readonly ICurrency Zar = new ZarCurrency();
        /// <summary>
        /// ZMW currency
        /// </summary>
        public static readonly ICurrency Zmw = new ZmwCurrency();
        /// <summary>
        /// ZWG currency
        /// </summary>
        public static readonly ICurrency Zwg = new ZwgCurrency();
        /// <summary>
        /// ZWL currency
        /// </summary>
        [Obsolete("Replaced by Zimbabwe Gold (ZWG) on 5 April 2024. Use CurrencyProvider.Zwg instead.")]
        public static readonly ICurrency Zwl = new ZwlCurrency();

        /// <summary>
        /// Returns all currencies that are currently in use.
        /// Retired currencies (marked with <see cref="ObsoleteAttribute"/>) are not included.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{ICurrency}"/> of the current currencies, ordered by ISO code.</returns>
        public static IEnumerable<ICurrency> GetCurrencies()
        {
            return CurrencyLookup.Current;
        }

        /// <summary>
        /// Returns all currencies, optionally including retired ones.
        /// Retired currencies help to resolve historical data, such as stored transactions.
        /// </summary>
        /// <param name="includeRetired">Whether to include retired currencies, for example BGN or HRK.</param>
        /// <returns>An <see cref="IEnumerable{ICurrency}"/> of the currencies, ordered by ISO code.</returns>
        public static IEnumerable<ICurrency> GetCurrencies(bool includeRetired)
        {
            return includeRetired ? CurrencyLookup.AllCurrencies : CurrencyLookup.Current;
        }

        /// <summary>
        /// Checks whether a currency has been retired from ISO 4217.
        /// </summary>
        /// <param name="currency">The currency to check.</param>
        /// <returns><c>true</c> if the currency is retired; otherwise, <c>false</c>.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="currency"/> is null.</exception>
        public static bool IsRetired(ICurrency currency)
        {
            if (currency is null)
            {
                throw new ArgumentNullException(nameof(currency));
            }

            return CurrencyLookup.RetiredIsoCodes.Contains(currency.IsoCode);
        }

#if NETSTANDARD2_0 || NET48

        /// <summary>
        /// Attempts to retrieve a currency, including a retired one, by its ISO 4217 alphabetic code (case-insensitive).
        /// </summary>
        /// <param name="isoCode">The ISO 4217 alphabetic code, for example EUR.</param>
        /// <param name="currency">When this method returns, contains the currency if found; otherwise, null.</param>
        /// <returns><c>true</c> if a currency was found; otherwise, <c>false</c>.</returns>
        public static bool TryGetCurrency(string isoCode, out ICurrency? currency)
        {
            return CurrencyLookup.TryGetByIsoCode(isoCode, out currency);
        }

        /// <summary>
        /// Attempts to retrieve a currency, including a retired one, by its ISO 4217 numeric code.
        /// Codes with fewer than three digits are padded with leading zeros, so "8" matches "008".
        /// </summary>
        /// <param name="numericCode">The ISO 4217 numeric code, for example 978.</param>
        /// <param name="currency">When this method returns, contains the currency if found; otherwise, null.</param>
        /// <returns><c>true</c> if a currency was found; otherwise, <c>false</c>.</returns>
        public static bool TryGetCurrencyByNumericCode(string numericCode, out ICurrency? currency)
        {
            return CurrencyLookup.TryGetByNumericCode(numericCode, out currency);
        }

#endif

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER

        /// <summary>
        /// Attempts to retrieve a currency, including a retired one, by its ISO 4217 alphabetic code (case-insensitive).
        /// </summary>
        /// <param name="isoCode">The ISO 4217 alphabetic code, for example EUR.</param>
        /// <param name="currency">When this method returns, contains the currency if found; otherwise, null.</param>
        /// <returns><c>true</c> if a currency was found; otherwise, <c>false</c>.</returns>
        public static bool TryGetCurrency(string isoCode, [NotNullWhen(true)] out ICurrency? currency)
        {
            return CurrencyLookup.TryGetByIsoCode(isoCode, out currency);
        }

        /// <summary>
        /// Attempts to retrieve a currency, including a retired one, by its ISO 4217 numeric code.
        /// Codes with fewer than three digits are padded with leading zeros, so "8" matches "008".
        /// </summary>
        /// <param name="numericCode">The ISO 4217 numeric code, for example 978.</param>
        /// <param name="currency">When this method returns, contains the currency if found; otherwise, null.</param>
        /// <returns><c>true</c> if a currency was found; otherwise, <c>false</c>.</returns>
        public static bool TryGetCurrencyByNumericCode(string numericCode, [NotNullWhen(true)] out ICurrency? currency)
        {
            return CurrencyLookup.TryGetByNumericCode(numericCode, out currency);
        }

#endif

        /// <summary>
        /// Holds the lookup tables. A nested class, so that they are built on first use,
        /// after the static currency fields above have been initialized.
        /// </summary>
        private static class CurrencyLookup
        {
            internal static readonly ICurrency[] Current =
            [
                Aed,
                Afn,
                All,
                Amd,
                Aoa,
                Ars,
                Aud,
                Awg,
                Azn,
                Bam,
                Bbd,
                Bdt,
                Bhd,
                Bif,
                Bmd,
                Bnd,
                Bob,
                Bov,
                Brl,
                Bsd,
                Btn,
                Bwp,
                Byn,
                Bzd,
                Cad,
                Cdf,
                Chf,
                Clp,
                Cny,
                Cop,
                Crc,
                Cup,
                Cve,
                Czk,
                Djf,
                Dkk,
                Dop,
                Dzd,
                Egp,
                Ern,
                Etb,
                Eur,
                Fjd,
                Fkp,
                Gbp,
                Gel,
                Ghs,
                Gip,
                Gmd,
                Gnf,
                Gtq,
                Gyd,
                Hkd,
                Hnl,
                Htg,
                Huf,
                Idr,
                Ils,
                Inr,
                Iqd,
                Irr,
                Isk,
                Jmd,
                Jod,
                Jpy,
                Kes,
                Kgs,
                Khr,
                Kmf,
                Kpw,
                Krw,
                Kwd,
                Kyd,
                Kzt,
                Lak,
                Lbp,
                Lkr,
                Lrd,
                Lsl,
                Lyd,
                Mad,
                Mdl,
                Mga,
                Mkd,
                Mmk,
                Mnt,
                Mop,
                Mru,
                Mur,
                Mvr,
                Mwk,
                Mxn,
                Myr,
                Mzn,
                Nad,
                Ngn,
                Nio,
                Nok,
                Npr,
                Nzd,
                Omr,
                Pab,
                Pen,
                Pgk,
                Php,
                Pkr,
                Pln,
                Pyg,
                Qar,
                Ron,
                Rsd,
                Rub,
                Rwf,
                Sar,
                Sbd,
                Scr,
                Sdg,
                Sek,
                Sgd,
                Shp,
                Sle,
                Sos,
                Srd,
                Ssp,
                Stn,
                Svc,
                Syp,
                Szl,
                Thb,
                Tjs,
                Tmt,
                Tnd,
                Top,
                Try,
                Ttd,
                Twd,
                Tzs,
                Uah,
                Ugx,
                Usd,
                Uyu,
                Uzs,
                Ves,
                Vnd,
                Vuv,
                Wst,
                Xaf,
                Xcd,
                Xcg,
                Xdr,
                Xof,
                Xpf,
                Yer,
                Zar,
                Zmw,
                Zwg,
            ];

#pragma warning disable CS0618 // Retired currencies are listed on purpose
            internal static readonly ICurrency[] Retired =
            [
                Bgn,
                Cuc,
                Hrk,
                Mro,
                Sll,
                Std,
                Vef,
                Zwl,
            ];
#pragma warning restore CS0618

            internal static readonly ICurrency[] AllCurrencies = Current
                .Concat(Retired)
                .OrderBy(currency => currency.IsoCode, StringComparer.Ordinal)
                .ToArray();

            internal static readonly HashSet<string> RetiredIsoCodes = new HashSet<string>(
                Retired.Select(currency => currency.IsoCode),
                StringComparer.OrdinalIgnoreCase);

            private static readonly Dictionary<string, ICurrency> ByIsoCode = AllCurrencies
                .ToDictionary(currency => currency.IsoCode, StringComparer.OrdinalIgnoreCase);

            private static readonly Dictionary<string, ICurrency> ByNumericCode = AllCurrencies
                .ToDictionary(currency => currency.NumericCode, StringComparer.Ordinal);

            internal static bool TryGetByIsoCode(string isoCode, out ICurrency? currency)
            {
                currency = null;
                if (string.IsNullOrWhiteSpace(isoCode))
                {
                    return false;
                }

                return ByIsoCode.TryGetValue(isoCode.Trim(), out currency);
            }

            internal static bool TryGetByNumericCode(string numericCode, out ICurrency? currency)
            {
                currency = null;
                if (string.IsNullOrWhiteSpace(numericCode))
                {
                    return false;
                }

                return ByNumericCode.TryGetValue(numericCode.Trim().PadLeft(3, '0'), out currency);
            }
        }
    }
}
