using System;
using System.Collections.Generic;
using System.Linq;

namespace EbInterface.Model
{
    /// <summary>
    /// Eine ebInterface-Rechnung, unabhängig von der Schema-Version (4.3 bis 6.1).
    /// Nicht abgebildet sind derzeit Erweiterungen (<c>Extension</c>), Signaturen, <c>AdditionalInformation</c>,
    /// <c>Classification</c>, Fremdwährungsangaben und <c>PresentationDetails</c>; sie gehen beim Lesen verloren.
    /// </summary>
    /// <remarks>EN 16931: keine Entsprechung (die Rechnung als Ganzes)</remarks>
    public sealed class EbInvoice
    {
        /// <summary>Version, aus der die Rechnung gelesen wurde; <see cref="EbInterfaceVersion.Unknown"/> bei neu erstellten Rechnungen.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public EbInterfaceVersion SourceVersion { get; set; }

        /// <summary>Erzeugendes System (Attribut <c>GeneratingSystem</c>).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string GeneratingSystem { get; set; } = string.Empty;

        /// <summary>Art des Dokuments.</summary>
        /// <remarks>EN 16931: BT-3 (teilweise: eigene Werte statt UNTDID 1001)</remarks>
        public DocumentType DocumentType { get; set; } = DocumentType.Invoice;

        /// <summary>Rechnungswährung nach ISO 4217, z. B. „EUR“.</summary>
        /// <remarks>EN 16931: BT-5</remarks>
        public string Currency { get; set; } = "EUR";

        /// <summary>Sprache (4.3/5.0: dreistellig, z. B. „ger“; ab 6.0: zweistellig, z. B. „de“).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Language { get; set; }

        /// <summary>Titel des Dokuments.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? DocumentTitle { get; set; }

        /// <summary>Kennzeichen „Duplikat“.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public bool? IsDuplicate { get; set; }

        /// <summary>Kennzeichen „manuelle Bearbeitung“.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public bool? ManualProcessing { get; set; }

        /// <summary>Rechnungsnummer.</summary>
        /// <remarks>EN 16931: BT-1</remarks>
        public string InvoiceNumber { get; set; } = string.Empty;

        /// <summary>Rechnungsdatum.</summary>
        /// <remarks>EN 16931: BT-2</remarks>
        public DateTime InvoiceDate { get; set; }

        /// <summary>Stornierte Originalrechnung.</summary>
        /// <remarks>EN 16931: BG-3</remarks>
        public DocumentReference? CancelledOriginalDocument { get; set; }

        /// <summary>Bezogene Dokumente.</summary>
        /// <remarks>EN 16931: BG-3</remarks>
        public List<DocumentReference> RelatedDocuments { get; } = new List<DocumentReference>();

        /// <summary>Lieferung.</summary>
        /// <remarks>EN 16931: BG-13</remarks>
        public DeliveryInformation? DeliveryInformation { get; set; }

        /// <summary>Rechnungssteller (Verkäufer); in ebInterface <c>Biller</c>.</summary>
        /// <remarks>EN 16931: BG-4</remarks>
        public Seller Seller { get; set; } = new Seller();

        /// <summary>Rechnungsempfänger (Käufer); in ebInterface <c>InvoiceRecipient</c>.</summary>
        /// <remarks>EN 16931: BG-7</remarks>
        public Buyer Buyer { get; set; } = new Buyer();

        /// <summary>Auftraggeber, falls abweichend vom Rechnungsempfänger.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public OrderingParty? OrderingParty { get; set; }

        /// <summary>Kopftext der Details.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? HeaderDescription { get; set; }

        /// <summary>Fußtext der Details.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? FooterDescription { get; set; }

        /// <summary>Positionslisten mit den Rechnungszeilen.</summary>
        /// <remarks>EN 16931: keine Entsprechung (Zeilengruppen)</remarks>
        public List<ItemList> ItemLists { get; } = new List<ItemList>();

        /// <summary>Alle Rechnungszeilen aller Positionslisten in Dokumentreihenfolge.</summary>
        /// <remarks>EN 16931: BG-25</remarks>
        public IEnumerable<InvoiceLine> AllInvoiceLines => ItemLists.SelectMany(list => list.InvoiceLines);

        /// <summary>Beträge nach der Steuer, z. B. Pfand (4.3 und 6.1).</summary>
        /// <remarks>EN 16931: BG-34</remarks>
        public List<BelowTheLineItem> BelowTheLineItems { get; } = new List<BelowTheLineItem>();

        /// <summary>Auf- und Abschläge auf Rechnungsebene.</summary>
        /// <remarks>EN 16931: BG-20, BG-21</remarks>
        public List<AllowanceCharge> AllowancesAndCharges { get; } = new List<AllowanceCharge>();

        /// <summary>Umsatzsteuer je Steuersatz.</summary>
        /// <remarks>EN 16931: BG-23</remarks>
        public List<VatBreakdown> VatBreakdowns { get; } = new List<VatBreakdown>();

        /// <summary>Sonstige Steuern.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public List<OtherTax> OtherTaxes { get; } = new List<OtherTax>();

        /// <summary>Gesamtbetrag brutto.</summary>
        /// <remarks>EN 16931: BT-112</remarks>
        public decimal TotalGrossAmount { get; set; }

        /// <summary>Bereits bezahlter Betrag (ab 5.0).</summary>
        /// <remarks>EN 16931: BT-113</remarks>
        public decimal? PrepaidAmount { get; set; }

        /// <summary>Rundungsbetrag (ab 5.0).</summary>
        /// <remarks>EN 16931: BT-114</remarks>
        public decimal? RoundingAmount { get; set; }

        /// <summary>Zu zahlender Betrag.</summary>
        /// <remarks>EN 16931: BT-115</remarks>
        public decimal PayableAmount { get; set; }

        /// <summary>Zahlungsart.</summary>
        /// <remarks>EN 16931: BG-16, BT-81 (teilweise: Art über die Klasse)</remarks>
        public PaymentMethod? PaymentMethod { get; set; }

        /// <summary>Zahlungsbedingungen.</summary>
        /// <remarks>EN 16931: BG-33</remarks>
        public PaymentConditions? PaymentConditions { get; set; }

        /// <summary>Freitext zur Rechnung.</summary>
        /// <remarks>EN 16931: BT-22 (teilweise)</remarks>
        public string? Comment { get; set; }
    }

    /// <summary>Art des Dokuments (Attribut <c>DocumentType</c>).</summary>
    /// <remarks>EN 16931: BT-3 (teilweise)</remarks>
    public enum DocumentType
    {
        /// <summary>Rechnung.</summary>
        Invoice,

        /// <summary>Anzahlungsrechnung.</summary>
        InvoiceForAdvancePayment,

        /// <summary>Teilrechnung.</summary>
        InvoiceForPartialDelivery,

        /// <summary>Schlussrechnung.</summary>
        FinalSettlement,

        /// <summary>Gutschrift.</summary>
        CreditMemo,

        /// <summary>Gutschriftsverfahren (Selbstfakturierung).</summary>
        SelfBilling,

        /// <summary>Nachträgliche Gutschrift.</summary>
        SubsequentCredit,

        /// <summary>Nachträgliche Belastung.</summary>
        SubsequentDebit,
    }

    /// <summary>Verweis auf ein anderes Dokument (stornierte oder bezogene Rechnung).</summary>
    /// <remarks>EN 16931: BG-3</remarks>
    public sealed class DocumentReference
    {
        /// <summary>Rechnungsnummer des Dokuments.</summary>
        /// <remarks>EN 16931: BT-25</remarks>
        public string InvoiceNumber { get; set; } = string.Empty;

        /// <summary>Datum des Dokuments.</summary>
        /// <remarks>EN 16931: BT-26</remarks>
        public DateTime? InvoiceDate { get; set; }

        /// <summary>Art des Dokuments.</summary>
        /// <remarks>EN 16931: BT-202</remarks>
        public DocumentType? DocumentType { get; set; }

        /// <summary>Freitext.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Comment { get; set; }
    }
}
