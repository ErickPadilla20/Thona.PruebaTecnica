using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class PersonaHelper
{
    private static readonly HashSet<string> Preposiciones = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "de", "del", "la", "las", "los", "el", "y", "e", "da", "das", "do", "dos", "san", "santa"
    };

    public static string NormalizarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) return string.Empty;

        nombre = Regex.Replace(nombre.Trim(), @"\s+", " ");
        nombre = new CultureInfo("es-MX").TextInfo.ToTitleCase(nombre.ToLowerInvariant());
        return nombre;
    }

    public static List<string> ObtenerPreposiciones(string nombreNormalizado)
    {
        if (string.IsNullOrWhiteSpace(nombreNormalizado))
            return new List<string>();

        return nombreNormalizado
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(p => Preposiciones.Contains(p))
            .Select(p => p.ToLowerInvariant())
            .Distinct()
            .OrderBy(p => p)
            .ToList();
    }

    public static string GenerarId(string nombreCompleto, DateTime fechaNacimiento)
    {
        var normalizado = NormalizarNombre(nombreCompleto);

        var tokens = normalizado
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !Preposiciones.Contains(t))
            .ToList();

        if (tokens.Count < 3)
            throw new InvalidOperationException("El nombre debe contener al menos nombre, primer apellido y segundo apellido.");

        string nombre = tokens[0];
        string apellidoPaterno = tokens[tokens.Count - 2];
        string apellidoMaterno = tokens[tokens.Count - 1];

        string part1 = TomarLetras(apellidoPaterno, 2);
        string part2 = TomarLetras(apellidoMaterno, 1);
        string part3 = TomarLetras(nombre, 1);
        string fecha = fechaNacimiento.ToString("ddMMyy");

        return $"{part1}{part2}{part3}{fecha}";
    }

    private static string TomarLetras(string valor, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return new string('X', cantidad);

        string limpio = QuitarAcentos(valor);
        limpio = new string(limpio.Where(char.IsLetter).ToArray()).ToUpperInvariant();

        if (limpio.Length >= cantidad)
            return limpio.Substring(0, cantidad);

        return limpio.PadRight(cantidad, 'X');
    }

    private static string QuitarAcentos(string texto)
    {
        string formD = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (char c in formD)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(c);
            if (uc != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    public static int CalcularEdad(DateTime fechaNacimiento)
    {
        var hoy = DateTime.Today;
        var edad = hoy.Year - fechaNacimiento.Year;

        if (fechaNacimiento.Date > hoy.AddYears(-edad))
            edad--;

        return edad;
    }
}