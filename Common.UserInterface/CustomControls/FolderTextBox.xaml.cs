using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Input;

namespace Common.UserInterface.CustomControls
{
    /// <summary>
    /// Interaction logic for FolderTextBox.xaml
    /// </summary>
    public partial class FolderTextBox : TextBox
    {
        public FolderTextBox()
        {
            InitializeComponent();
        }

        public DialogType Type { get; set; }
        public string Title { get; set; } = "Select file...";
        public string? Filter { get; set; } = null; // e.g. "VS Solution file (*.sln)|*.sln|txt files (*.txt)|*.txt|All files (*.*)|*.*";
        public bool MultiSelect = false;

        private void Button_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Type == DialogType.Folder)
            {
                using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
                {
                    if (Directory.Exists(Text))
                    {
                        dialog.RootFolder = Environment.SpecialFolder.Desktop;
                        dialog.SelectedPath = Text;
                    }
                    var result = dialog.ShowDialog();
                    if (result == System.Windows.Forms.DialogResult.OK)
                    {
                        Text = dialog.SelectedPath;
                    }
                }
            }
            else if(Type == DialogType.File)
            {
                using (var dialog = new System.Windows.Forms.OpenFileDialog())
                {
                    if (Filter != null)
                    {
                        dialog.Filter = Filter;
                    }
                    var parentDir = Path.GetDirectoryName(Text);
                    if (Directory.Exists(parentDir))
                    {
                        dialog.InitialDirectory = parentDir;
                    }
                    dialog.Title = Title;
                    dialog.Multiselect = MultiSelect;
                    dialog.ValidateNames = true;
                    var result = dialog.ShowDialog();
                    if (result == System.Windows.Forms.DialogResult.OK)
                    {
                        Text = dialog.FileName;
                    }
                }
            }
        }

        public enum DialogType
        {
            Folder,
            File
        }

        private void InternalTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox tb)
            {
                // The text box needs to have the focus for Select to work
                var f = tb.Focus();
                // Move the caret to the end of the text box
                tb.Select(tb.Text.Length, 0);
            }
        }
    }
}
