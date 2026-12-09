using System;

namespace EbInterface.Model
{
    /// <summary>Umsatzsteuer zu einem Steuersatz (5.0+: <c>Tax/TaxItem</c>, 4.3: <c>Tax/VAT/VATItem</c>).</summary>
    /// <remarks>EN 16931: BG-23</remarks>
    public sealed class VatBreakdown
    {
        /// <summary>Bemessungsgrundlage.</summary>
        /// <remarks>EN 16931: BT-116</remarks>
        public decimal TaxableAmount { get; set; }

        /// <summary>Steuersatz in Prozent; 0 bei Steuerbefreiung.</summary>
        /// <remarks>EN 16931: BT-119</remarks>
        public decimal TaxPercent { get; set; }

        /// <summary>Steuerkategorie nach UNCL 5305, z. B. „S“ (ab 5.0).</summary>
        /// <remarks>EN 16931: BT-118 (teilweise)</remarks>
        public string? TaxCategoryCode { get; set; }

        /// <summary>Steuerbetrag (ab 5.0 optional).</summary>
        /// <remarks>EN 16931: BT-117</remarks>
        public decimal? TaxAmount { get; set; }

        /// <summary>Begründung der Steuerbefreiung (4.3).</summary>
        /// <remarks>EN 16931: BT-120</remarks>
        public string? TaxExemptionReason { get; set; }

        /// <summary>Code der Steuerbefreiung (4.3).</summary>
        /// <remarks>EN 16931: BT-121</remarks>
        public string? TaxExemptionCode { get; set; }

        /// <summary>Freitext (ab 5.0).</summary>
        /// <remarks>EN 16931: BT-120</remarks>
        public string? Comment { get; set; }
    }

    /// <summary>Sonstige Steuer (Element <c>OtherTax</c>).</summary>
    /// <remarks>EN 16931: keine Entsprechung</remarks>
    public sealed class OtherTax
    {
        /// <summary>Bemessungsgrundlage (ab 6.0).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public decimal? TaxableAmount { get; set; }

        /// <summary>Steuersatz in Prozent (ab 6.0).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public decimal? TaxPercent { get; set; }

        /// <summary>Steuerkategorie (ab 6.0).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? TaxCategoryCode { get; set; }

        /// <summary>Betrag.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public decimal TaxAmount { get; set; }

        /// <summary>Bezeichnung.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string Comment { get; set; } = string.Empty;
    }

    /// <summary>Lieferung (Element <c>Delivery</c>).</summary>
    /// <remarks>EN 16931: BG-13 (Rechnung), BG-37 (Zeile)</remarks>
    public sealed class DeliveryInformation
    {
        /// <summary>Lieferscheinnummer o. Ä.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? DeliveryId { get; set; }

        /// <summary>Lieferdatum; <c>null</c>, wenn ein Zeitraum angegeben ist.</summary>
        /// <remarks>EN 16931: BT-72 (Rechnung), BT-187 (Zeile)</remarks>
        public DateTime? Date { get; set; }

        /// <summary>Beginn des Leistungszeitraums.</summary>
        /// <remarks>EN 16931: BT-73 (Rechnung), BT-134 (Zeile)</remarks>
        public DateTime? PeriodFrom { get; set; }

        /// <summary>Ende des Leistungszeitraums.</summary>
        /// <remarks>EN 16931: BT-74 (Rechnung), BT-135 (Zeile)</remarks>
        public DateTime? PeriodTo { get; set; }

        /// <summary>Lieferanschrift.</summary>
        /// <remarks>EN 16931: BG-15 (Rechnung), BG-38 (Zeile)</remarks>
        public Address? Address { get; set; }

        /// <summary>Ansprechperson.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public Contact? Contact { get; set; }

        /// <summary>Beschreibung (bei e-Rechnung.gv.at höchstens 500 Zeichen).</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Description { get; set; }
    }
}
