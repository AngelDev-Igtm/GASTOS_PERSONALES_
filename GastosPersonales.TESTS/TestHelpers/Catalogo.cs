using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace GastosPersonales.TESTS
{
    internal static class Catalogo
    {
        // Elimina diferencias de espaciado entre tokens conservando literales y operadores.
        public static IEnumerable<string> Tokens(string ddl)
        {
            return Regex.Matches(ddl, @"'(?:''|[^'])*'|\w+|<>|<=|>=|\|\||[^\s]")
                .Cast<Match>().Select(m => m.Value);
        }

        public static string[] Estructura(BaseSintetica db)
        {
            return db.Columna("SELECT sql FROM sqlite_schema WHERE name NOT GLOB 'sqlite_*' ORDER BY type,name")
                .SelectMany(Tokens).ToArray();
        }
    }
}
