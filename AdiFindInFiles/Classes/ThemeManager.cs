#region FileHeader
// -----------------------------------------------------------------------
//  Versionskontrolle
// -----------------------------------------------------------------------
// 
//  Copyright (c) 1992-2026; AB_DATE
//  Alle Rechte vorbehalten.
// 
//  'VISUALPLAN' und 'PowerPlan' sind Markennamen von AB_DATE.
// 
//  'MicroStation', 'MDL', und 'MicroCSL' sind Markennamen der Bentley
//  Systems, Inc.
// 
//  Die Urheberrechte an diesem Quellcode liegen bei der Firma AB_DATE.
//  Veränderungen sowie die Weitergabe des Quelltextes und/oder Teile
//  des Quelltextes sind ohne Genehmigung der Firma AB_DATE nicht er-
//  laubt.
// 
// -----------------------------------------------------------------------
#endregion

using System.Windows;

namespace AdiFindInFiles.Classes;

public static class ThemeManager
{
    public static void Apply(string sTheme)
    {
        ResourceDictionary dict = new()
        {
            Source = new Uri($"pack://application:,,,/Themes/{sTheme}.xaml", UriKind.Absolute)
        };

        // The theme is always the first merged dictionary
        var merged = Application.Current.Resources.MergedDictionaries;
        if (merged.Count > 0) merged[0] = dict;
        else merged.Add(dict);
    }
}