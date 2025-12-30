namespace WpfCharSuche.Api.Services
{
    public class PatternCounter
    {
        public int CountPattern(string text, string pattern)
        {
            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(pattern))
                return 0;

            

            int count = 0;
            int index = 0;

            while ((index = text.IndexOf(pattern, index, StringComparison.Ordinal)) != -1)
            {
                count++;
                index += pattern.Length;
            }

            return count;
        }

    }
}
