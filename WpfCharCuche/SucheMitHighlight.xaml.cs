using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfCharSuche
{
    /// <summary>
    /// Interaction logic for SucheMitHighlight.xaml
    /// </summary>
    public partial class SucheMitHighlight : Window
    {
        private PatternCounter pc = new PatternCounter();
        public SucheMitHighlight()
        {
            InitializeComponent();
            this.IsEnabled = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string originalText = GetDocumentText();
            string patternOriginal = TextBoxWort.Text;

            if (string.IsNullOrWhiteSpace(patternOriginal))
            {
                LabelResult.Content = "Bitte geben Sie ein Zeichen/Wort ein.";
                return;
            }
            bool considerCase = CheckBoxCase.IsChecked == true;

            string textForSearch = considerCase ? originalText : originalText.ToLower();
            string patternForSearch = considerCase ? patternOriginal : patternOriginal.ToLower();

            int count = pc.CountPattern(textForSearch, patternForSearch);
            List<int> positions = pc.FindPositions(textForSearch, patternForSearch);

            // 4. Подсветка в оригинальном тексте
            HighlichtPositions(positions, patternOriginal);

            // 5. Вывод результата
            if (count == 0)
                LabelResult.Content = $"'{patternOriginal}' wurde nicht gefunden.";
            else
                LabelResult.Content = $"'{patternOriginal}' wurde {count} mal gefunden.";
        }



        private void HighlichtPositions(List<int> positions, string pattern)
        {
            TextRange full = new TextRange(
                RichTextBoxText.Document.ContentStart,
                RichTextBoxText.Document.ContentEnd);

            
            full.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Transparent);

            if (string.IsNullOrEmpty(pattern) || positions.Count == 0)
                return;

            TextPointer start = RichTextBoxText.Document.ContentStart;

            foreach (int pos in positions)
            {
                TextPointer pStart = GetTextPositionAtOffset(start, pos);
                TextPointer pEnd = GetTextPositionAtOffset(start, pos + pattern.Length);

                if (pStart != null && pEnd != null)
                {
                    TextRange range = new TextRange(pStart, pEnd);
                    range.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Yellow);
                }
            }
        }
        
        private TextPointer GetTextPositionAtOffset(TextPointer start, int offset)
        {
            int count = 0;
            TextPointer current = start;

            while (current != null)
            {
                if (current.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = current.GetTextInRun(LogicalDirection.Forward);

                    if (count + textRun.Length >= offset)
                    {
                        return current.GetPositionAtOffset(offset - count);
                    }
                    count += textRun.Length;
                }
                current = current.GetNextContextPosition(LogicalDirection.Forward);
            }

            return null;
        }
        private string GetDocumentText()
        {
            StringBuilder sb = new StringBuilder();
            TextPointer pointer = RichTextBoxText.Document.ContentStart;

            while (pointer != null)
            {
                if (pointer.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    sb.Append(pointer.GetTextInRun(LogicalDirection.Forward));
                }
                pointer = pointer.GetNextContextPosition(LogicalDirection.Forward);
            }

            return sb.ToString();
        }
    }
}
