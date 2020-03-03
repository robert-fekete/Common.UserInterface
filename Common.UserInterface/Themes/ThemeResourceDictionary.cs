using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Common.UserInterface.Themes
{
    // I am sorry this is so ugly/hackish...
    // Source: https://www.wpftutorial.net/MergedDictionaryPerformance.html
    public class ThemeResourceDictionary : ResourceDictionary
    {
        private static Uri darkSource =  new Uri(@"pack://application:,,,/Common.UserInterface;component/Themes/Dark/Constants.xaml", UriKind.Absolute);
        private static Uri lightSource = new Uri(@"pack://application:,,,/Common.UserInterface;component/Themes/Light/Constants.xaml", UriKind.Absolute);

        private Theme currentTheme = Theme.Dark;
        private Uri? currentSource;
        private static readonly Dictionary<Uri, ResourceDictionary> loadedThemes = new Dictionary<Uri, ResourceDictionary>();

        public ThemeResourceDictionary()
        {
            UpdateSource();
        }

        public Color ThemeColor
        {
            get => (Color)this["ThemeColor"];
            set
            {
                this["ThemeColor"] = value;
            }
        }

        public Theme CurrentTheme
        {
            get => currentTheme;
            set
            {
                currentTheme = value;
                UpdateSource();
            }
        }

        public new Uri? Source
        {
            get => currentSource;
            set
            {
                if (value == null || currentSource == value)
                {
                    return;
                }

                currentSource = value;

                if (!loadedThemes.ContainsKey(value))
                {
                    // If the dictionary is not yet loaded, load it by setting
                    // the source of the base class
                    base.Source = value;

                    // add it to the cache
                    loadedThemes.Add(value, this);
                }
                else
                {
                    // If the dictionary is already loaded, get it from the cache
                    MergedDictionaries.Add(loadedThemes[value]);
                }
            }
        }

        private void UpdateSource()
        {
            Source = CurrentTheme == Theme.Dark ? darkSource : lightSource;
        }
    }
}
