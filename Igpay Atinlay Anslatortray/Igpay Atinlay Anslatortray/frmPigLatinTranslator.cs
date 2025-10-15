namespace Igpay_Atinlay_Anslatortray
{
    public partial class frmPigLatinTranslator : Form
    {

        public frmPigLatinTranslator()
        {
            InitializeComponent();



        }

// Pseudocode:
// - If input is null or empty -> return false
// - Track whether we encountered any letter (hasLetter = false)
// - For each character c in the word:
//     - If c is a letter:
//         - set hasLetter = true
//         - if c is not uppercase -> return false
// - After the loop: return hasLetter (true if at least one letter and all letters were uppercase; false otherwise)
private bool FindIfAllCaps(string word)
{
    if (string.IsNullOrEmpty(word))
        return false;

    bool hasLetter = false;
    foreach (char c in word)
    {
        if (char.IsLetter(c))
        {
            hasLetter = true;
            if (!char.IsUpper(c))
                return false;
        }
    }

    return hasLetter;
}
        private static int FindFirstMatchingLetterIndex(string word, string[] array)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (array.Contains(word[i].ToString()))
                { 

                    return i;
                }
            }
            return -1; // No matching letter found
        }

        private void btnTranslate_Click(object sender, EventArgs e)
        {
            string[] consonants = {"B", "C", "D", "F", "G", "H", "J", "K", "L", "M", "N", "P", "Q", "R", "S", "T",
                "V", "W", "X", "Z", "b", "c", "d", "f", "g", "h", "j", "k", "l", "m", "n", "p", "q", "r", "s", "t",
                "w", "x", "z", "y", "Y" };
            string[] vowels = { "A", "E", "I", "O", "U", "a", "e", "i", "o", "u"};
            string englishString = txtEnglish.Text;
            string[] words = englishString.Split(' ');
            string[] upperCase = {"B", "C", "D", "F", "G", "H", "J", "K", "L", "M", "N", "P", "Q", "R", "S", "T",
                "V", "W", "X", "Y", "Z", "A", "E", "I", "O", "U"};
            string[] lowerCase = {"b", "c", "d", "f", "g", "h", "j", "k", "l", "m", "n", "p", "q", "s", "t",
                "w", "x", "y", "z", "a", "e", "i", "o", "u"};
            string[] vowelsButWithY = { "A", "E", "I", "O", "U", "Y", "a", "e", "i", "o", "u", "y" };


            foreach (var word in words)
            {
                string pigLatinWord = word.Substring(FindFirstMatchingLetterIndex(word, vowelsButWithY));

                int vowelsIndex = FindFirstMatchingLetterIndex(word, vowelsButWithY);
                int capitalIndex = FindFirstMatchingLetterIndex(word, upperCase);
                
                
                //All caps
                if (FindIfAllCaps(word))
                {
                    pigLatinWord = char.ToUpper(pigLatinWord[0]) + pigLatinWord[1..];
                    txtPigLatin.Text += pigLatinWord + word[0..vowelsIndex] + "AY ";
                }

                //y as consonant
                else if (word[0] == 'y' || word[0] == 'Y')
                {
                    pigLatinWord = word.Substring(FindFirstMatchingLetterIndex(word, vowels));
                    txtPigLatin.Text += pigLatinWord + word[0..vowelsIndex].ToLower() + "yay ";
                }

                //Title case
                else if (capitalIndex == 0 && consonants.Contains(word[0].ToString()))
                {
                    pigLatinWord = char.ToUpper(pigLatinWord[0]) + pigLatinWord[1..];
                    txtPigLatin.Text += pigLatinWord + word[0..vowelsIndex].ToLower() + "ay ";
                }

                //lowercase
                else if (consonants.Contains(word[0].ToString()))

                {
                    txtPigLatin.Text += pigLatinWord + word[0..vowelsIndex].ToLower() + "ay ";
                }

                //vowel
                else if (vowels.Contains(word[0].ToString()))
                {
                    pigLatinWord = word + "way";
                    txtPigLatin.Text += pigLatinWord + " ";
                }

                

                //y as vowel
                else if (consonants.Contains(word[0..].ToString()))
                {
                    pigLatinWord = word.Substring(FindFirstMatchingLetterIndex(word, vowelsButWithY));
                    txtPigLatin.Text += pigLatinWord + word[0..vowelsIndex].ToLower() + "ay ";
                }

            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEnglish.Clear();
            txtPigLatin.Clear();
        }
    }
}


