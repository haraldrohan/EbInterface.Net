using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using EbInterface.Model;

namespace EbInterface.Tests
{
    /// <summary>
    /// Jeder öffentliche Typ und jede öffentliche Eigenschaft im Modell nennt ihre Kennung in der EN 16931
    /// (docs/entscheidungen-7.0.md, Punkt 1): <c>&lt;remarks&gt;EN 16931: BT-10&lt;/remarks&gt;</c> oder
    /// <c>&lt;remarks&gt;EN 16931: keine Entsprechung&lt;/remarks&gt;</c>.
    /// </summary>
    public class ModelDocumentationTests
    {
        private const string Prefix = "EN 16931: ";
        private static readonly Regex Identifier = new Regex(@"\bB[TG]-\d+\b");

        private static readonly Assembly Library = typeof(EbInvoice).Assembly;

        private static XDocument LoadDocumentation() =>
            XDocument.Load(Path.Combine(AppContext.BaseDirectory, Library.GetName().Name + ".xml"));

        /// <summary>Doku-IDs aller öffentlichen Typen und ihrer selbst deklarierten öffentlichen Eigenschaften.</summary>
        private static IEnumerable<string> ModelMembers() =>
            Library.GetExportedTypes()
                .Where(t => t.Namespace == "EbInterface.Model")
                .SelectMany(t => new[] { "T:" + t.FullName }.Concat(
                    t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                        .Select(p => $"P:{t.FullName}.{p.Name}")));

        /// <summary>Liefert alle Mitglieder ohne gültigen Vermerk, mit Grund.</summary>
        internal static List<string> Findings(XDocument documentation, IEnumerable<string> members)
        {
            Dictionary<string, XElement> docs = documentation.Descendants("member")
                .ToDictionary(m => (string)m.Attribute("name")!);
            var findings = new List<string>();
            foreach (string member in members)
            {
                string? remarks = docs.TryGetValue(member, out XElement? doc) ? doc.Element("remarks")?.Value.Trim() : null;
                if (remarks == null)
                    findings.Add($"{member}: kein <remarks>");
                else if (!remarks.StartsWith(Prefix, StringComparison.Ordinal))
                    findings.Add($"{member}: <remarks> beginnt nicht mit „{Prefix}“: {remarks}");
                else if (!Identifier.IsMatch(remarks) && !remarks.Contains("keine Entsprechung"))
                    findings.Add($"{member}: weder BT-/BG-Kennung noch „keine Entsprechung“: {remarks}");
            }
            return findings;
        }

        [Fact]
        public void Every_model_member_names_its_en16931_identifier()
        {
            List<string> members = ModelMembers().ToList();
            Assert.True(members.Count > 150, $"Nur {members.Count} Mitglieder gefunden – Modell nicht erkannt?");

            Assert.Empty(Findings(LoadDocumentation(), members));
        }

        [Fact]
        public void Missing_remarks_are_reported()
        {
            XDocument docs = LoadDocumentation();
            docs.Descendants("member").Single(m => (string)m.Attribute("name")! == "P:EbInterface.Model.EbInvoice.InvoiceNumber")
                .Element("remarks")!.Remove();

            string finding = Assert.Single(Findings(docs, ModelMembers()));
            Assert.Equal("P:EbInterface.Model.EbInvoice.InvoiceNumber: kein <remarks>", finding);
        }

        [Fact]
        public void Members_without_documentation_are_reported()
        {
            XDocument docs = LoadDocumentation();
            docs.Descendants("member").Single(m => (string)m.Attribute("name")! == "T:EbInterface.Model.Seller").Remove();

            Assert.Equal(new[] { "T:EbInterface.Model.Seller: kein <remarks>" }, Findings(docs, ModelMembers()));
        }

        [Theory]
        [InlineData("EN16931: BT-1", "beginnt nicht mit")]
        [InlineData("EN 16931: siehe Norm", "weder BT-/BG-Kennung")]
        public void Malformed_remarks_are_reported(string remarks, string expected)
        {
            XDocument docs = LoadDocumentation();
            docs.Descendants("member").Single(m => (string)m.Attribute("name")! == "P:EbInterface.Model.EbInvoice.InvoiceNumber")
                .Element("remarks")!.Value = remarks;

            Assert.Contains(expected, Assert.Single(Findings(docs, ModelMembers())));
        }
    }
}
