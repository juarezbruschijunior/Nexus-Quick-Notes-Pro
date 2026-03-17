using System;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace NexusQuickNotesPro
{
    public partial class MainWindow : Window
    {
        private readonly string saveFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notes.txt");
        private bool isLoaded = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Allow window dragging when clicking on the background border
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Update the window opacity dynamically
            if (this.IsInitialized)
            {
                this.Opacity = e.NewValue;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Load previously saved notes
                if (File.Exists(saveFilePath))
                {
                    NotesTextBox.Text = File.ReadAllText(saveFilePath);
                    NotesTextBox.Select(NotesTextBox.Text.Length, 0); // Focus at the end
                }
            }
            catch (Exception)
            {
                // Silently ignore loading errors in a minimalist note app
            }
            
            // Set initial opacity from slider (e.g., 0.85)
            this.Opacity = OpacitySlider.Value;
            isLoaded = true;
        }

        private void NotesTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // Auto-save when text changes (only active after initial load completes to avoid overwriting existing data with empty string during init)
            if (isLoaded)
            {
                SaveNotes();
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Guarantee data integrity on exit
            SaveNotes();
        }

        private void SaveNotes()
        {
            try
            {
                File.WriteAllText(saveFilePath, NotesTextBox.Text);
            }
            catch (Exception)
            {
                // Fail silently to avoid interrupting the user on auto-save
            }
        }
    }
}
