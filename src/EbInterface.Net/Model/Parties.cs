using System;
using System.Collections.Generic;

namespace EbInterface.Model
{
    /// <summary>Gemeinsame Angaben von Rechnungssteller, Rechnungsempfänger und Auftraggeber.</summary>
    /// <remarks>EN 16931: BG-4 (Verkäufer), BG-7 (Käufer)</remarks>
    public abstract class Party
    {
        // Nur die Parteien dieser Bibliothek (Seller, Buyer, OrderingParty) – eigene Ableitungen könnte der Writer nicht abbilden.
        internal Party()
        {
        }

        /// <summary>UID-Nummer; „00000000“, wenn keine vorhanden ist.</summary>
        /// <remarks>EN 16931: BT-31 (Verkäufer), BT-48 (Käufer)</remarks>
        public string VatIdentificationNumber { get; set; } = string.Empty;

        /// <summary>Weitere Kennungen, z. B. Firmenbuchnummer (FN), Firmenbuchgericht (FBG), Firmensitz (FS).</summary>
        /// <remarks>EN 16931: BT-29, BT-30, BT-32 (Verkäufer), BT-46, BT-47 (Käufer)</remarks>
        public List<FurtherIdentification> FurtherIdentifications { get; } = new List<FurtherIdentification>();

        /// <summary>Auftragsreferenz dieser Partei (beim Rechnungsempfänger: die Auftragsreferenz für e-Rechnung.gv.at).</summary>
        /// <remarks>EN 16931: BT-14 (Verkäufer), BT-13 (Käufer)</remarks>
        public OrderReference? OrderReference { get; set; }

        /// <summary>Anschrift.</summary>
        /// <remarks>EN 16931: BG-5 (Verkäufer), BG-8 (Käufer)</remarks>
        public Address? Address { get; set; }

        /// <summary>Ansprechperson (in 4.3 aus <c>Address/Salutation</c> und <c>Address/Contact</c>).</summary>
        /// <remarks>EN 16931: BG-6 (Verkäufer), BG-9 (Käufer)</remarks>
        public Contact? Contact { get; set; }
    }

    /// <summary>Rechnungssteller (Verkäufer); in ebInterface das Element <c>Biller</c>.</summary>
    /// <remarks>EN 16931: BG-4</remarks>
    public sealed class Seller : Party
    {
        /// <summary>Lieferantennummer beim Rechnungsempfänger.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? InvoiceRecipientsBillerId { get; set; }
    }

    /// <summary>Rechnungsempfänger (Käufer); in ebInterface das Element <c>InvoiceRecipient</c>.</summary>
    /// <remarks>EN 16931: BG-7</remarks>
    public sealed class Buyer : Party
    {
        /// <summary>Kundennummer beim Rechnungssteller.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? BillersInvoiceRecipientId { get; set; }

        /// <summary>Buchungskreis.</summary>
        /// <remarks>EN 16931: BT-19 (teilweise)</remarks>
        public string? AccountingArea { get; set; }

        /// <summary>Kennung der Unterorganisation.</summary>
        /// <remarks>EN 16931: BT-19 (teilweise)</remarks>
        public string? SubOrganizationId { get; set; }
    }

    /// <summary>Auftraggeber.</summary>
    /// <remarks>EN 16931: keine Entsprechung</remarks>
    public sealed class OrderingParty : Party
    {
        /// <summary>Kennung des Auftraggebers beim Rechnungssteller.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string BillersOrderingPartyId { get; set; } = string.Empty;
    }

    /// <summary>Weitere Kennung einer Partei (Element <c>FurtherIdentification</c>).</summary>
    /// <remarks>EN 16931: BT-29, BT-30, BT-32, BT-46, BT-47 (je nach Art)</remarks>
    public sealed class FurtherIdentification
    {
        /// <summary>Art der Kennung, z. B. „FN“, „FBG“, „FS“, „DVR“.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string IdentificationType { get; set; } = string.Empty;

        /// <summary>Wert.</summary>
        /// <remarks>EN 16931: BT-29, BT-30, BT-32, BT-46, BT-47 (je nach Art)</remarks>
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>Auftragsreferenz (Element <c>OrderReference</c>).</summary>
    /// <remarks>EN 16931: BT-13, BT-14</remarks>
    public sealed class OrderReference
    {
        /// <summary>Auftrags- bzw. Bestellnummer.</summary>
        /// <remarks>EN 16931: BT-14 (Verkäufer), BT-13 (Käufer)</remarks>
        public string OrderId { get; set; } = string.Empty;

        /// <summary>Datum der Bestellung.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public DateTime? ReferenceDate { get; set; }

        /// <summary>Beschreibung.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string? Description { get; set; }
    }

    /// <summary>Anschrift.</summary>
    /// <remarks>EN 16931: BG-5 (Verkäufer), BG-8 (Käufer), BG-15 (Lieferung), BG-38 (Lieferung der Zeile)</remarks>
    public sealed class Address
    {
        /// <summary>Kennungen der Anschrift, z. B. GLN.</summary>
        /// <remarks>EN 16931: BT-71 (Lieferung), BT-186 (Lieferung der Zeile)</remarks>
        public List<AddressIdentifier> AddressIdentifiers { get; } = new List<AddressIdentifier>();

        /// <summary>Name.</summary>
        /// <remarks>EN 16931: BT-27 (Verkäufer), BT-44 (Käufer), BT-70 (Lieferung), BT-185 (Lieferung der Zeile)</remarks>
        public string Name { get; set; } = string.Empty;

        /// <summary>Handelsname (ab 5.0).</summary>
        /// <remarks>EN 16931: BT-28 (Verkäufer), BT-45 (Käufer)</remarks>
        public string? TradingName { get; set; }

        /// <summary>Straße und Hausnummer.</summary>
        /// <remarks>EN 16931: BT-35 (Verkäufer), BT-50 (Käufer), BT-75 (Lieferung) (teilweise)</remarks>
        public string? Street { get; set; }

        /// <summary>Postfach.</summary>
        /// <remarks>EN 16931: BT-36 (Verkäufer), BT-51 (Käufer), BT-76 (Lieferung) (teilweise)</remarks>
        public string? POBox { get; set; }

        /// <summary>Ort.</summary>
        /// <remarks>EN 16931: BT-37 (Verkäufer), BT-52 (Käufer), BT-77 (Lieferung)</remarks>
        public string Town { get; set; } = string.Empty;

        /// <summary>Postleitzahl.</summary>
        /// <remarks>EN 16931: BT-38 (Verkäufer), BT-53 (Käufer), BT-78 (Lieferung)</remarks>
        public string Zip { get; set; } = string.Empty;

        /// <summary>Ländercode nach ISO 3166-1, z. B. „AT“.</summary>
        /// <remarks>EN 16931: BT-40 (Verkäufer), BT-55 (Käufer), BT-80 (Lieferung)</remarks>
        public string? CountryCode { get; set; }

        /// <summary>Ländername, z. B. „Österreich“.</summary>
        /// <remarks>EN 16931: keine Entsprechung</remarks>
        public string CountryName { get; set; } = string.Empty;

        /// <summary>Telefonnummern.</summary>
        /// <remarks>EN 16931: BT-42 (Verkäufer), BT-57 (Käufer) (teilweise: in der EN beim Kontakt)</remarks>
        public List<string> Phones { get; } = new List<string>();

        /// <summary>E-Mail-Adressen.</summary>
        /// <remarks>EN 16931: BT-43 (Verkäufer), BT-58 (Käufer) (teilweise: in der EN beim Kontakt)</remarks>
        public List<string> Emails { get; } = new List<string>();
    }

    /// <summary>Kennung einer Anschrift (Element <c>AddressIdentifier</c>).</summary>
    /// <remarks>EN 16931: BT-71, BT-186</remarks>
    public sealed class AddressIdentifier
    {
        /// <summary>Art, z. B. „GLN“, „DUNS“, „ProprietaryAddressID“.</summary>
        /// <remarks>EN 16931: BT-71, BT-186 (Kennungsschema)</remarks>
        public string? Type { get; set; }

        /// <summary>Wert.</summary>
        /// <remarks>EN 16931: BT-71, BT-186</remarks>
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>Ansprechperson.</summary>
    /// <remarks>EN 16931: BG-6 (Verkäufer), BG-9 (Käufer)</remarks>
    public sealed class Contact
    {
        /// <summary>Anrede.</summary>
        /// <remarks>EN 16931: BT-41 (Verkäufer), BT-56 (Käufer) (teilweise)</remarks>
        public string? Salutation { get; set; }

        /// <summary>Name.</summary>
        /// <remarks>EN 16931: BT-41 (Verkäufer), BT-56 (Käufer)</remarks>
        public string Name { get; set; } = string.Empty;

        /// <summary>Telefonnummern.</summary>
        /// <remarks>EN 16931: BT-42 (Verkäufer), BT-57 (Käufer)</remarks>
        public List<string> Phones { get; } = new List<string>();

        /// <summary>E-Mail-Adressen.</summary>
        /// <remarks>EN 16931: BT-43 (Verkäufer), BT-58 (Käufer)</remarks>
        public List<string> Emails { get; } = new List<string>();
    }
}
