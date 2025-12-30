using System;
using System.Collections.Generic;
using System.Text;

namespace WpfCharSuche
{
    internal class PatternCounter
    {
        private bool compareAtPosition(int start, string text, string pattern)
        {
            for (int i = 0; i < pattern.Length; i++)
            {
                if (text[start + i] != pattern[i])
                    return false;
            }
            return true;
        }

        public int CountPattern(string text, string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern))
                return 0;

            int count = 0;

            for (int i = 0; i <= text.Length - pattern.Length; i++)
            {
                if (compareAtPosition(i, text, pattern))
                    count++;
            }
            return count;
        }

        public List<int> FindPositions(string text, string pattern)
        {
            List<int> positions = new List<int>();

            if (string.IsNullOrWhiteSpace(pattern))
                return positions;

            for (int i = 0; i <= text.Length - pattern.Length; i++)
            {
                if (compareAtPosition(i, text, pattern))
                    positions.Add(i);
            }
            return positions;
        }
    }
}

