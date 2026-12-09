using System;
using System.Collections.Generic;

namespace EbInterface.Model
{
    /// <summary>Zahlungsart. Konkrete Arten: <see cref="UniversalBankTransaction"/>, <see cref="SepaDirectDebit"/>,
    /// <see cref="NoPayment"/>, <see cref="DirectDebit"/>, <see cref="PaymentCard"/>, <see cref="OtherPayment"/>.</summary>
    /// <remarks>EN 16931: BG-16, BT-81 (teilweise: Art über die Klasse)</remarks>
    public abstract class PaymentMethod
    {
        // Nur die Zahlungsarten dieser Bibliothek – eine eigene Ableitung würde sonst beim Schreiben falsch abgebildet.
        internal PaymentMethod()
        {
        }

        /// <summary>Freitext zur Zahlung.</summary>
        /// <remarks>EN 16931: BT-82</remarks>
        public string? Comment { get; set; }
    }

    /// <summary>Überweisung.</summary>
    /// <remarks>EN 16931: BG-16, BG-17</remarks>
    public sealed class UniversalBankTransaction : PaymentMethod
    {
        /// <summary>Empfängerkonten (bei e-Rechnung.gv.at genau eines).</summary>
        /// <remarks>EN 16931: BG-17</remarks>
        public List<BankAccount> BeneficiaryAccounts { get; } = new List<BankAccount>();

        /// <summary>Zahlungsreferenz.</summary>
        /// <remarks>EN 16931: BT-83 (teilweise)</remarks>
        public string? PaymentReference { get; set; }

        /// <summary>Prüfsumme der Zahlungsreferenz.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? PaymentReferenceCheckSum { get; set; }

        /// <summary>Zahlung an einen Konsolidator.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public bool? ConsolidatorPayable { get; set; }
    }

    /// <summary>Bankverbindung.</summary>
    /// <remarks>EN 16931: BG-17</remarks>
    public sealed class BankAccount
    {
        /// <summary>Name der Bank.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? BankName { get; set; }

        /// <summary>Bankleitzahl.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? BankCode { get; set; }

        /// <summary>Art der Bankleitzahl (Ländercode).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? BankCodeType { get; set; }

        /// <summary>BIC.</summary>
        /// <remarks>EN 16931: BT-86</remarks>
        public string? Bic { get; set; }

        /// <summary>Kontonummer.</summary>
        /// <remarks>EN 16931: BT-84 (teilweise)</remarks>
        public string? BankAccountNumber { get; set; }

        /// <summary>IBAN.</summary>
        /// <remarks>EN 16931: BT-84</remarks>
        public string? Iban { get; set; }

        /// <summary>Kontoinhaber.</summary>
        /// <remarks>EN 16931: BT-85</remarks>
        public string? BankAccountOwner { get; set; }
    }

    /// <summary>SEPA-Lastschrift.</summary>
    /// <remarks>EN 16931: BG-19</remarks>
    public sealed class SepaDirectDebit : PaymentMethod
    {
        /// <summary>Art: „B2C“ oder „B2B“.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Type { get; set; }

        /// <summary>BIC.</summary>
        /// <remarks>EN 16931: BT-215 (teilweise)</remarks>
        public string? Bic { get; set; }

        /// <summary>IBAN des Zahlungspflichtigen.</summary>
        /// <remarks>EN 16931: BT-91</remarks>
        public string? Iban { get; set; }

        /// <summary>Kontoinhaber.</summary>
        /// <remarks>EN 16931: BT-216</remarks>
        public string? BankAccountOwner { get; set; }

        /// <summary>Gläubiger-ID.</summary>
        /// <remarks>EN 16931: BT-90</remarks>
        public string? CreditorId { get; set; }

        /// <summary>Mandatsreferenz.</summary>
        /// <remarks>EN 16931: BT-89</remarks>
        public string? MandateReference { get; set; }

        /// <summary>Einzugsdatum.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public DateTime? DebitCollectionDate { get; set; }
    }

    /// <summary>Keine Zahlung (Gutschrift oder 0-Euro-Rechnung).</summary>
    /// <remarks>EN 16931: keine Entsprechung</remarks>
    public sealed class NoPayment : PaymentMethod
    {
    }

    /// <summary>Lastschrift ohne weitere Angaben (nur 4.3).</summary>
    /// <remarks>EN 16931: BG-19 (teilweise)</remarks>
    public sealed class DirectDebit : PaymentMethod
    {
    }

    /// <summary>Kartenzahlung (ab 5.0).</summary>
    /// <remarks>EN 16931: BG-18</remarks>
    public sealed class PaymentCard : PaymentMethod
    {
        /// <summary>Kartennummer (üblicherweise gekürzt).</summary>
        /// <remarks>EN 16931: BT-87</remarks>
        public string PrimaryAccountNumber { get; set; } = string.Empty;

        /// <summary>Karteninhaber.</summary>
        /// <remarks>EN 16931: BT-88</remarks>
        public string? CardHolderName { get; set; }
    }

    /// <summary>Andere Zahlungsart (ab 5.0).</summary>
    /// <remarks>EN 16931: BG-16 (teilweise)</remarks>
    public sealed class OtherPayment : PaymentMethod
    {
    }

    /// <summary>Zahlungsbedingungen.</summary>
    /// <remarks>EN 16931: BG-33</remarks>
    public sealed class PaymentConditions
    {
        /// <summary>Zahlungsziel.</summary>
        /// <remarks>EN 16931: BT-9</remarks>
        public DateTime? DueDate { get; set; }

        /// <summary>Skonti.</summary>
        /// <remarks>EN 16931: BG-35</remarks>
        public List<Discount> Discounts { get; } = new List<Discount>();

        /// <summary>Mindestzahlung.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public decimal? MinimumPayment { get; set; }

        /// <summary>Freitext.</summary>
        /// <remarks>EN 16931: BT-20</remarks>
        public string? Comment { get; set; }
    }

    /// <summary>Skonto.</summary>
    /// <remarks>EN 16931: BG-35</remarks>
    public sealed class Discount
    {
        /// <summary>Zahlung bis zu diesem Datum.</summary>
        /// <remarks>EN 16931: BT-170</remarks>
        public DateTime PaymentDate { get; set; }

        /// <summary>Basisbetrag.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public decimal? BaseAmount { get; set; }

        /// <summary>Prozentsatz.</summary>
        /// <remarks>EN 16931: BT-171</remarks>
        public decimal? Percentage { get; set; }

        /// <summary>Betrag.</summary>
        /// <remarks>EN 16931: BT-172</remarks>
        public decimal? Amount { get; set; }
    }
}
