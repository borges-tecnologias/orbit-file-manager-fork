using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using Avalonia.Markup.Xaml;

namespace Orbit;

/// <summary>
/// Interface translations. The English text is the key, so untranslated text simply stays English.
/// The language follows the desktop (LANGUAGE, LC_ALL, LC_MESSAGES, LANG); ORBIT_LANG=en|pt-BR overrides it.
/// Translations are embedded from i18n/&lt;lang&gt;.json.
/// </summary>
public static class L
{
    /// <summary>The language in use, e.g. "pt-BR", or "en" when Orbit shows its original English text.</summary>
    // declared before map: static initializers run in order, and Load() sets this
    public static string Language { get; private set; } = "en";

    static readonly Dictionary<string, string> map = Load();

    /// <summary>Translates a fixed piece of text.</summary>
    public static string T(string en) => en != null && map != null && map.TryGetValue(en, out var s) ? s : en;

    /// <summary>Translates text with values in it: L.F($"Copied {n} items") looks up "Copied {0} items".</summary>
    public static string F(FormattableString fs) => string.Format(CultureInfo.CurrentCulture, T(fs.Format), fs.GetArguments());

    static Dictionary<string, string> Load()
    {
        try
        {
            var lang = Pick();
            if (lang == null) return null;
            using var stream = typeof(L).Assembly.GetManifestResourceStream($"Orbit.i18n.{lang}.json");
            if (stream == null) return null;
            var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(stream);
            Language = lang;
            try { CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(lang); } catch { }
            return dict;
        }
        catch { return null; }
    }

    /// <summary>The translation to load (only those Orbit ships), or null for English.</summary>
    static string Pick()
    {
        foreach (var v in new[] { "ORBIT_LANG", "LANGUAGE", "LC_ALL", "LC_MESSAGES", "LANG" })
        {
            var value = Environment.GetEnvironmentVariable(v);
            if (string.IsNullOrWhiteSpace(value)) continue;
            foreach (var part in value.Split(':', StringSplitOptions.RemoveEmptyEntries))
            {
                var code = part.Split('.', '@')[0].Replace('_', '-');
                if (code.Equals("C", StringComparison.OrdinalIgnoreCase) || code.Equals("POSIX", StringComparison.OrdinalIgnoreCase)) return null;
                if (code.StartsWith("pt", StringComparison.OrdinalIgnoreCase)) return "pt-BR";
                if (code.StartsWith("en", StringComparison.OrdinalIgnoreCase)) return null;
            }
            // LANGUAGE named only languages Orbit doesn't have: fall through to the locale
        }
        return null;
    }
}

/// <summary>In AXAML: Text="{local:Tr 'Settings'}".</summary>
public sealed class TrExtension : MarkupExtension
{
    public TrExtension() { }
    public TrExtension(string key) => Key = key;
    public string Key { get; set; }
    public override object ProvideValue(IServiceProvider serviceProvider) => L.T(Key);
}
