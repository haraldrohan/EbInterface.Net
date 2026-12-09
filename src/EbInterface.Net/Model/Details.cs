using System;
using System.Collections.Generic;

namespace EbInterface.Model
{
    /// <summary>Positionsliste (Element <c>ItemList</c>).</summary>
    /// <remarks>EN 16931: keine Entsprechung (Zeilengruppen)</remarks>
    public sealed class ItemList
    {
        /// <summary>Kopftext.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? HeaderDescription { get; set; }

        /// <summary>Rechnungszeilen.</summary>
        /// <remarks>EN 16931: BG-25</remarks>
        public List<InvoiceLine> InvoiceLines { get; } = new List<InvoiceLine>();

        /// <summary>Fußtext.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? FooterDescription { get; set; }
    }

    /// <summary>Rechnungszeile (Element <c>ListLineItem</c>).</summary>
    /// <remarks>EN 16931: BG-25</remarks>
    public sealed class InvoiceLine
    {
        /// <summary>Positionsnummer.</summary>
        /// <remarks>EN 16931: BT-126 (teilweise)</remarks>
        public string? PositionNumber { get; set; }

        /// <summary>Bezeichnungen der Leistung.</summary>
        /// <remarks>EN 16931: BT-153, BT-154 (teilweise)</remarks>
        public List<string> Descriptions { get; } = new List<string>();

        /// <summary>Artikelnummern.</summary>
        /// <remarks>EN 16931: BT-155, BT-156, BT-157 (je nach Art)</remarks>
        public List<ArticleNumber> ArticleNumbers { get; } = new List<ArticleNumber>();

        /// <summary>Menge.</summary>
        /// <remarks>EN 16931: BT-129</remarks>
        public decimal Quantity { get; set; }

        /// <summary>Mengeneinheit, z. B. „STK“ oder UN/ECE-Code „C62“.</summary>
        /// <remarks>EN 16931: BT-130 (teilweise)</remarks>
        public string Unit { get; set; } = string.Empty;

        /// <summary>Einzelpreis netto.</summary>
        /// <remarks>EN 16931: BT-146</remarks>
        public decimal UnitPrice { get; set; }

        /// <summary>Preiseinheit: Der Einzelpreis gilt für diese Menge.</summary>
        /// <remarks>EN 16931: BT-149</remarks>
        public decimal? BaseQuantity { get; set; }

        /// <summary>Auf- und Abschläge dieser Zeile.</summary>
        /// <remarks>EN 16931: BG-27, BG-28</remarks>
        public List<AllowanceCharge> AllowancesAndCharges { get; } = new List<AllowanceCharge>();

        /// <summary>Lieferung dieser Zeile.</summary>
        /// <remarks>EN 16931: BG-37, BG-26</remarks>
        public DeliveryInformation? DeliveryInformation { get; set; }

        /// <summary>Auftragsreferenz des Rechnungsstellers.</summary>
        /// <remarks>EN 16931: BT-200, BT-201</remarks>
        public LineOrderReference? BillersOrderReference { get; set; }

        /// <summary>Auftragsreferenz des Rechnungsempfängers (für den Bund mit Bestellpositionsnummer).</summary>
        /// <remarks>EN 16931: BT-188, BT-132</remarks>
        public LineOrderReference? InvoiceRecipientsOrderReference { get; set; }

        /// <summary>Steuerbemessungsgrundlage der Zeile (ab 5.0).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public decimal? TaxableAmount { get; set; }

        /// <summary>Steuersatz in Prozent; 0 bei Steuerbefreiung.</summary>
        /// <remarks>EN 16931: BT-152</remarks>
        public decimal TaxPercent { get; set; }

        /// <summary>Steuerkategorie nach UNCL 5305, z. B. „S“ (ab 5.0).</summary>
        /// <remarks>EN 16931: BT-151</remarks>
        public string? TaxCategoryCode { get; set; }

        /// <summary>Steuerbetrag der Zeile (ab 5.0, optional).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public decimal? TaxAmount { get; set; }

        /// <summary>Begründung der Steuerbefreiung (4.3: <c>TaxExemption</c>; ab 5.0: <c>TaxItem/Comment</c> der Zeile).</summary>
        /// <remarks>EN 16931: BT-194</remarks>
        public string? TaxExemptionReason { get; set; }

        /// <summary>Code der Steuerbefreiung (4.3: Attribut <c>TaxExemptionCode</c>).</summary>
        /// <remarks>EN 16931: BT-195</remarks>
        public string? TaxExemptionCode { get; set; }

        /// <summary>Zeilenbetrag netto.</summary>
        /// <remarks>EN 16931: BT-131</remarks>
        public decimal LineItemAmount { get; set; }
    }

    /// <summary>Artikelnummer.</summary>
    /// <remarks>EN 16931: BT-155, BT-156, BT-157 (je nach Art)</remarks>
    public sealed class ArticleNumber
    {
        /// <summary>Art, z. B. „GTIN“, „InvoiceRecipientsArticleNumber“, „BillersArticleNumber“.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Type { get; set; }

        /// <summary>Wert.</summary>
        /// <remarks>EN 16931: BT-155, BT-156, BT-157 (je nach Art)</remarks>
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>Auftragsreferenz auf Zeilenebene.</summary>
    /// <remarks>EN 16931: BT-188, BT-132 (Käufer), BT-200, BT-201 (Verkäufer)</remarks>
    public sealed class LineOrderReference
    {
        /// <summary>Auftrags- bzw. Bestellnummer.</summary>
        /// <remarks>EN 16931: BT-188 (Käufer), BT-200 (Verkäufer)</remarks>
        public string OrderId { get; set; } = string.Empty;

        /// <summary>Datum der Bestellung.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public DateTime? ReferenceDate { get; set; }

        /// <summary>Beschreibung.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Description { get; set; }

        /// <summary>Bestellpositionsnummer.</summary>
        /// <remarks>EN 16931: BT-132 (Käufer), BT-201 (Verkäufer)</remarks>
        public string? OrderPositionNumber { get; set; }
    }

    /// <summary>Betrag nach der Steuer (Element <c>BelowTheLineItem</c>, 4.3 und 6.1).</summary>
    /// <remarks>EN 16931: BG-34</remarks>
    public sealed class BelowTheLineItem
    {
        /// <summary>Bezeichnung.</summary>
        /// <remarks>EN 16931: BT-180</remarks>
        public string Description { get; set; } = string.Empty;

        /// <summary>Betrag.</summary>
        /// <remarks>EN 16931: BT-179</remarks>
        public decimal LineItemAmount { get; set; }

        /// <summary>Grund.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Reason { get; set; }

        /// <summary>Datum zum Grund.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public DateTime? ReasonDate { get; set; }
    }

    /// <summary>Art eines Auf- oder Abschlags.</summary>
    /// <remarks>EN 16931: BG-20, BG-21 (Rechnung), BG-27, BG-28 (Zeile)</remarks>
    public enum AllowanceChargeKind
    {
        /// <summary>Abschlag, Rabatt (in ebInterface <c>Reduction</c>).</summary>
        Allowance,

        /// <summary>Aufschlag (in ebInterface <c>Surcharge</c>).</summary>
        Charge,

        /// <summary>Sonstige umsatzsteuerpflichtige Abgabe.</summary>
        OtherVatableTax,
    }

    /// <summary>Auf- oder Abschlag auf Zeilen- oder Rechnungsebene (in ebInterface <c>Reduction</c>, <c>Surcharge</c>,
    /// <c>OtherVATableTax</c> bzw. die Varianten <c>…ListLineItem</c>).</summary>
    /// <remarks>EN 16931: BG-20, BG-21 (Rechnung), BG-27, BG-28 (Zeile)</remarks>
    public sealed class AllowanceCharge
    {
        /// <summary>Art.</summary>
        /// <remarks>EN 16931: BG-20, BG-21 (Rechnung), BG-27, BG-28 (Zeile)</remarks>
        public AllowanceChargeKind Kind { get; set; }

        /// <summary>Basisbetrag.</summary>
        /// <remarks>EN 16931: BT-93, BT-100 (Rechnung), BT-137, BT-142 (Zeile)</remarks>
        public decimal? BaseAmount { get; set; }

        /// <summary>Prozentsatz.</summary>
        /// <remarks>EN 16931: BT-94, BT-101 (Rechnung), BT-138, BT-143 (Zeile)</remarks>
        public decimal? Percentage { get; set; }

        /// <summary>Betrag.</summary>
        /// <remarks>EN 16931: BT-92, BT-99 (Rechnung), BT-136, BT-141 (Zeile)</remarks>
        public decimal? Amount { get; set; }

        /// <summary>Freitext.</summary>
        /// <remarks>EN 16931: BT-97, BT-104 (Rechnung), BT-139, BT-144 (Zeile)</remarks>
        public string? Comment { get; set; }

        /// <summary>Kennung der Abgabe (nur <see cref="AllowanceChargeKind.OtherVatableTax"/>).</summary>
        /// <remarks>EN 16931: BT-193 (teilweise)</remarks>
        public string? TaxId { get; set; }

        /// <summary>Steuersatz in Prozent (Rechnungsebene und sonstige Abgaben).</summary>
        /// <remarks>EN 16931: BT-96, BT-103</remarks>
        public decimal? TaxPercent { get; set; }

        /// <summary>Steuerkategorie nach UNCL 5305 (ab 5.0).</summary>
        /// <remarks>EN 16931: BT-95, BT-102 (teilweise)</remarks>
        public string? TaxCategoryCode { get; set; }
    }
}
