namespace File_Encryption_and_Decryption
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private Dictionary<char,char> getCode()
        {
            var codes = new Dictionary<char, char>()
            { {'A','('},{'a','[' },{'B',')' },{'b',';' },{'C',']' },{'c','\'' },{'D','\\'},{'d','"' },{'E','{' },{'e','*' },{'F','%' },{'f','3' },{'G','@' },{'g','1' },{'H','.' },{'h',',' },{'I','>' },{'i','/' },{'J','}' },{'j','0'},{'K','-'},{'k','2'},{'L','5'},{'l','='},{'M','?'},{'m','!'},{'N','4'},{'n','$'},{'O','^'},{'o','7'},{'P','9'},{'p','_'},{'Q','+'},{'q','&'},{'R','l'},{'r','~'},{'S','n'},{'s','<'},{'T','A'},{'t','o'},{'U',':'},{'u','a'},{'V','b'},{'v','L'},{'W','s'},{'w','G'},{'X','i'},{'x','V'},{'Y','e'},{'y','P'},{'Z','g'},{'z','x'} };
            
            return codes;
        }

        private void encryptButton_Click(object sender, EventArgs e)
        {
            // Grabs the codes for encryption
            var codes = getCode();

            // Gets the input from the textbox and defines a new text.
            var inputText = inputTextBox.Text;
            var newText = "";

            // Loops through each individual character of inputted text.
            for (int i = 0; i < inputText.Length; i++)
            {
                // Gets the current character of the inputted text
                char character = inputText[i];
                char newChar = character;

                // Loops through the codes' key-value pairs
                foreach (var items in codes)
                {
                    // Checks if the currently selected character is a valid value in the codes dictionary
                    if (items.Key == character)
                    {
                        // Assigns the new char as the value's associated key.
                        newChar = items.Value;
                    }
                }

                // The character wasn't a valid key and adds the character to the text.
                newText += newChar;
            }

            // Sets the input text to the new text.
            inputTextBox.Text = newText;
        }

        private void decryptButton_Click(object sender, EventArgs e)
        {
            // Grabs the codes for encryption
            var codes = getCode();

            // Gets the input from the textbox and defines a new text.
            var inputText = inputTextBox.Text;
            var newText = "";

            // Loops through each individual character of inputted text.
            for (int i = 0; i < inputText.Length; i++)
            {
                // Gets the current character of the inputted text
                char character = inputText[i];
                char newChar = character;

                // Loops through the codes' key-value pairs
                foreach (var items in codes)
                {
                    // Checks if the currently selected character is a valid value in the codes dictionary
                    if (items.Value == character)
                    {
                        // Assigns the new char as the value's associated key.
                        newChar = items.Key;
                    }
                }

                // The character wasn't a valid key and adds the character to the text.
                newText += newChar;
            }

            // Sets the input text to the new text.
            inputTextBox.Text = newText;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Closes the program
            this.Close();
        }
    }
}
