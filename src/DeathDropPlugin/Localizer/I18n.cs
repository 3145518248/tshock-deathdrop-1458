using System;
using System.Globalization;
using System.Reflection;
using GetText;
using TShockAPI;

namespace Localizer;

internal static class I18n
{
	private static readonly Catalog C = GetCatalog();

	private static Catalog GetCatalog()
	{
		CultureInfo culture = new CultureInfo("en-US");
		try
		{
			Type i18nType = typeof(TShock).Assembly.GetType("TShockAPI.I18n");
			PropertyInfo property = i18nType?.GetProperty("TranslationCultureInfo", BindingFlags.Static | BindingFlags.NonPublic);
			if (property?.GetValue(null) is CultureInfo current && !string.IsNullOrEmpty(current.Name))
			{
				culture = current;
			}
		}
		catch
		{
			// TShockAPI 的内部结构变了也照常回退到 en-US
		}

		Assembly assembly = Assembly.GetExecutingAssembly();
		string resource = "i18n." + culture.Name + ".mo";
		if (assembly.GetManifestResourceInfo(resource) == null)
		{
			return new Catalog();
		}
		return new Catalog(assembly.GetManifestResourceStream(resource));
	}

	public static string GetString(FormattableStringAdapter text)
	{
		return C.GetString(text);
	}

	public static string GetString(FormattableString text)
	{
		return C.GetString(text);
	}

	public static string GetString(FormattableStringAdapter text, params object[] args)
	{
		return C.GetString(text, args);
	}
}