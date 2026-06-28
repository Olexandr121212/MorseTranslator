namespace MorseTranslator.Logic
{
    public static class Translator
    {
        private static readonly char[] Letters = {
            'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M',
            'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z',
            '1', '2', '3', '4', '5', '6', '7', '8', '9', '0'
        };

        private static readonly string[] MorseCodes = {
            ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--",
            "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
            ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----.", "-----\""
        };

        public static string ToMorse(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "Порожній рядок!";

            input = input.ToUpper();
            string result = "";

            foreach (char character in input)
            {
                if (character == ' ')
                {
                    result += "/ ";
                    continue;
                }

                int index = Array.IndexOf(Letters, character);

                if (index != -1)
                    result += MorseCodes[index] + " ";
            }

            return result.Trim();
        }

        public static string FromMorse(string morseInput)
        {
            if (string.IsNullOrWhiteSpace(morseInput)) return "Порожній рядок!";

            string[] morseSymbols = morseInput.Split(' ');
            string result = "";

            foreach (string symbol in morseSymbols)
            {
                if (symbol == "/")
                {
                    result += " ";
                    continue;
                }

                if (string.IsNullOrEmpty(symbol)) continue;

                int index = Array.IndexOf(MorseCodes, symbol);

                if (index != -1)
                    result += Letters[index];
                else
                    result += "?";
            }

            return result;
        }
    }
}