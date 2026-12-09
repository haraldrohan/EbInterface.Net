using System.Reflection;
using System.Text.RegularExpressions;
using EbInterface.Model;

namespace EbInterface.Tests
{
    /// <summary>
    /// docs/begriffe.md nennt in der letzten Tabellenspalte Typen und Eigenschaften der Bibliothek. Dieser Test stellt
    /// sicher, dass es sie gibt – damit das Glossar nach Umbenennungen nicht veraltet.
    /// </summary>
    public class GlossaryTests
    {
        private static readonly Assembly Library = typeof(EbInvoice).Assembly;
        private static readonly Regex CodeSpan = new Regex("`([^`]+)`");

        private static string GlossaryPath()
        {
            for (DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                string candidate = Path.Combine(dir.FullName, "docs", "begriffe.md");
                if (File.Exists(candidate))
                    return candidate;
            }
            throw new FileNotFoundException("docs/begriffe.md nicht gefunden (Repository-Wurzel oberhalb des Testausgabeordners erwartet).");
        }

        /// <summary>Alle Namen aus der letzten Spalte der Tabellen, deren Kopf mit „EbInterface.Net“ endet.</summary>
        private static List<string> GlossaryNames()
        {
            var names = new List<string>();
            bool inTable = false;
            foreach (string line in File.ReadAllLines(GlossaryPath()))
            {
                if (!line.StartsWith("|"))
                {
                    inTable = false;
                    continue;
                }
                string[] cells = line.Trim().Trim('|').Split('|');
                string last = cells[cells.Length - 1].Trim();
                if (last == "EbInterface.Net")
                {
                    inTable = true;
                    continue;
                }
                if (!inTable || last.StartsWith("---"))
                    continue;
                names.AddRange(CodeSpan.Matches(last).Cast<Match>().Select(m => m.Groups[1].Value));
            }
            return names;
        }

        /// <summary>Löst „Typ.Eigenschaft.Eigenschaft“ oder „Enum.Wert“ auf; null, wenn alles passt, sonst der Grund.</summary>
        internal static string? Resolve(string name)
        {
            string[] parts = name.Split('.');
            Type[] candidates = Library.GetExportedTypes().Where(t => t.Name == parts[0]).ToArray();
            if (candidates.Length != 1)
                return candidates.Length == 0 ? $"Typ „{parts[0]}“ gibt es nicht" : $"Typ „{parts[0]}“ ist mehrdeutig";

            Type current = candidates[0];
            foreach (string part in parts.Skip(1))
            {
                if (current.IsEnum)
                {
                    if (!Enum.GetNames(current).Contains(part))
                        return $"„{current.Name}“ hat keinen Wert „{part}“";
                    return null;
                }
                PropertyInfo? property = current.GetProperty(part, BindingFlags.Public | BindingFlags.Instance);
                if (property == null)
                    return $"„{current.Name}“ hat keine Eigenschaft „{part}“";
                current = ElementType(property.PropertyType);
            }
            return null;
        }

        private static Type ElementType(Type type)
        {
            Type unwrapped = Nullable.GetUnderlyingType(type) ?? type;
            if (unwrapped.IsGenericType && unwrapped != typeof(string))
            {
                Type? enumerable = unwrapped.GetInterfaces().Concat(new[] { unwrapped })
                    .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
                if (enumerable != null)
                    return enumerable.GetGenericArguments()[0];
            }
            return unwrapped;
        }

        [Fact]
        public void Every_name_in_the_glossary_exists_in_the_library()
        {
            List<string> names = GlossaryNames();
            Assert.True(names.Count > 100, $"Nur {names.Count} Namen gefunden – Tabellen nicht erkannt?");

            string[] problems = names.Distinct().Select(n => (Name: n, Problem: Resolve(n)))
                .Where(x => x.Problem != null).Select(x => $"{x.Name}: {x.Problem}").ToArray();
            Assert.Empty(problems);
        }

        [Theory]
        [InlineData("Buyer.OrderReference.OrderId")]
        [InlineData("UniversalBankTransaction.BeneficiaryAccounts.Iban")]
        [InlineData("AllowanceChargeKind.OtherVatableTax")]
        [InlineData("ValidationProfile.ERechnungGvAt")]
        public void Paths_through_properties_lists_and_enums_resolve(string name) => Assert.Null(Resolve(name));

        [Theory]
        [InlineData("Biller", "gibt es nicht")]
        [InlineData("EbInvoice.Biller", "keine Eigenschaft")]
        [InlineData("AllowanceChargeKind.Reduction", "keinen Wert")]
        [InlineData("Buyer.OrderReference.OrderNumber", "keine Eigenschaft")]
        public void Old_or_misspelled_names_are_reported(string name, string expected) =>
            Assert.Contains(expected, Resolve(name));
    }
}
