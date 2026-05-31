using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Statistical_Attack
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The frequency of characters in the English language, ordered from most frequent to least frequent.
        string[] alphabetFrequencyDescending = new string[27] { ".", "E", "S", "T", "O", "I", "A", "U", "B", "N", "M", "D", "H", "C", "G", "L", "R", "Y", "F", "P", "K", "V", "W", "Q", "J", "Z", "X" };

        // The letters of the English alphabet in order, with a space at the end.
        string[] alphabetsInOrder = new string[27] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", " " };

        List<string> encryptedLines = new List<string>(); // A list to store the lines of the encrypted text.

        string decryptedMessage; // A string to store the decrypted message.

        Dictionary<string, List<string>> charListMapping = new Dictionary<string, List<string>>(); // a dictionary to map each character to its own list for easier list manipulation (so that if else statements for each of the alphabet can be avoided for each new case)
        /// <summary>
        /// takes all the characters that make up the encrypted message, and returns a list of all the characters in the message, with each index of the list being a character - list can contain multiple instances of the same char, to find the highest frequency char
        /// </summary>
        /// <param name="encryptedLines">this is a list that holds every single line from the encrypted text file</param>
        /// <returns>a list of all the characters in the encrypted message</returns>
        private List<string> GetChars(List<string> encryptedLines)
        {
            List<string> encryptedChars = new List<string>(); // a list to store all the characters in the message

            foreach (string line in encryptedLines)
            {
                foreach (char character in line)
                {
                    encryptedChars.Add(character.ToString()); // add each character in the line to the list of characters
                }
            }
            
            return encryptedChars; // returns a list of the raw characters in the message.
        }


        /// <summary>
        /// splits the passed in encrypted message into its individual characters, and returns a list of all the characters in the message, with each index of the list being a character - this builds the conversion factor list used to convert the entire message with the decrypt message method
        /// </summary>
        /// <param name="encryptedChars">this argument serves as the list of characters from the file, and will be used to determine the frequency of each character</param>
        /// <returns>a list of the decrypted characters</returns>
        private string[] BuildDecryptionKey(List<string> encryptedChars)
        {
            string[] decryptedChars = new string[27]; // a list to store the decrypted version of each character in the message

            List<List<string>> charLists = new List<List<string>>(); // creates a list to store all the lists of each of the alphabets

            try
            {
                // a seperate list for each of the different characters
                List<string> a = new List<string>();
                List<string> b = new List<string>();
                List<string> c = new List<string>();
                List<string> d = new List<string>();
                List<string> e = new List<string>();
                List<string> f = new List<string>();
                List<string> g = new List<string>();
                List<string> h = new List<string>();
                List<string> i = new List<string>();
                List<string> j = new List<string>();
                List<string> k = new List<string>();
                List<string> l = new List<string>();
                List<string> m = new List<string>();
                List<string> n = new List<string>();
                List<string> o = new List<string>();
                List<string> p = new List<string>();
                List<string> q = new List<string>();
                List<string> r = new List<string>();
                List<string> s = new List<string>();
                List<string> t = new List<string>();
                List<string> u = new List<string>();
                List<string> v = new List<string>();
                List<string> w = new List<string>();
                List<string> x = new List<string>();
                List<string> y = new List<string>();
                List<string> z = new List<string>();
                List<string> space = new List<string>();


                // maps all the alphabets to its specific lists
                // with this, the program can easily add the characters to the respective lists by just looking up the character in the dictionary, and then adding the character to the list that is mapped to that character in the dictionary, which is much more efficient than using if else statements for each of the characters, and less work on the programmer
                charListMapping.Add("A", a);
                charListMapping.Add("B", b);
                charListMapping.Add("C", c);
                charListMapping.Add("D", d);
                charListMapping.Add("E", e);
                charListMapping.Add("F", f);
                charListMapping.Add("G", g);
                charListMapping.Add("H", h);
                charListMapping.Add("I", i);
                charListMapping.Add("J", j);
                charListMapping.Add("K", k);
                charListMapping.Add("L", l);
                charListMapping.Add("M", m);
                charListMapping.Add("N", n);
                charListMapping.Add("O", o);
                charListMapping.Add("P", p);
                charListMapping.Add("Q", q);
                charListMapping.Add("R", r);
                charListMapping.Add("S", s);
                charListMapping.Add("T", t);
                charListMapping.Add("U", u);
                charListMapping.Add("V", v);
                charListMapping.Add("W", w);
                charListMapping.Add("X", x);
                charListMapping.Add("Y", y);
                charListMapping.Add("Z", z);
                charListMapping.Add(" ", space);

                // looks through the encrypted chars list for the chars, and if this character is in the char mapping list (which it should be) adds the character into the respective list
                foreach (string character in encryptedChars)
                {
                    if (charListMapping.ContainsKey(character))
                    {
                        charListMapping[character].Add(character); // adds the char to its corresponding list
                    }
                }

                // looks through each key in the dictionary and adds the lists of all alphabets into the charLists
                foreach (string key in charListMapping.Keys)
                {
                    if (charListMapping[key].Count != 0)
                    {
                        charLists.Add(charListMapping[key]); // adds each of the lists to the list of lists, so that they can be easily manipulated by index
                    }
                }

                int[] listCounts = new int[charLists.Count]; // list to hold the counts each of the individual alphabet lists

                // look through each list in charLists, and updates a second list with the counts of all the lists in charLists
                foreach (List<string> list in charLists)
                {
                    listCounts[charLists.IndexOf(list)] = list.Count; // updates the list of counts with the count of each of the lists in charLists, with the index being the same as the index of the list in charLists, so that the count can be easily looked up by index when finding the most frequently occurring characters in the message
                }


                // this loop populates the decrypted char list with the most frequency
                for (int i1 = 0; i1 < charLists.Count; i1++)
                {
                    int indexOfListWithHighestCount = Array.IndexOf(listCounts, listCounts.Max()); // finds the index of the list with the highest count, which is the most frequently occurring character in the message
                    int indexOfHighestFrequencyCharInAlphabetList = Array.IndexOf(alphabetsInOrder, charLists[indexOfListWithHighestCount][0]); // retrieves the index of the most frequently occurring character in the message in the alphabet list (class scope)
                    decryptedChars[indexOfHighestFrequencyCharInAlphabetList] = alphabetFrequencyDescending[i1]; // adds the decrypted version of the most frequently occurring character in the message to the decryption key list, with the index being the same as the index of the most frequently occurring character in the alphabet list (class scope)

                    listCounts[indexOfListWithHighestCount] = 0; // sets the count of the list with the highest count to 0, so that it is not used again in the next iteration of the loop, and the next most frequently occurring character can be found in the next iteration of the loop
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("An error occurred: " + e.Message);
            }

            return decryptedChars; // returns the decryption key list, which is a list of the decrypted version of each character in the message, with the index being the same as the index of the character in the alphabet list (class scope)

        }


        /// <summary>
        /// decrypts the passed in encrypted message as a whole, and returns the decrypted message as a whole, in string format, with a space being represented by a space, and a line break being separated by 2 spaces
        /// </summary>
        /// <param name="encryptedMessage">this argument serves as the message that will be decoded as a whole by this function</param>
        /// <param name="alphabets">a list to hold all the alphabets in order
        /// <param name="decryptionKey"> holds the decrypted alphabets, that are returned from the decrypt char method, with this list being index matched to the actual alphabets (A in the alphabets would be index related to its decrypted version)
        /// <returns></returns>
        private string DecryptMessage(List<string> encryptedMessage, string[] alphabets, string[] decryptionKey)
        {
            string decryptedMessage = "";

            try
            {
                foreach (string line in encryptedMessage)
                {
                    if (line.Length != 0)
                    {
                        // executes if the line is not a line break, which is represented by an empty string in the encrypted lines list
                        foreach (char character in line)
                        {
                            // excecutes if the character is an alphabet, existent in the mapping key
                            decryptedMessage += decryptionKey[Array.IndexOf(alphabets, character.ToString())]; // reconstructs the string with the depcrypted version of each alphabet
                        }
                    }
                    else
                    {
                        // executes if the character is a line break, which is represented by an empty string in the decrypted message
                        decryptedMessage += "\n\n"; // adds a line break to the decrypted message being constructed if a line break is spotted in the list (marked by an empty string in the encrypted message)
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("An error occurred: " + e.Message);
            }
            
            return decryptedMessage; // returns the decrypted message as a whole, in string format, with a space being represented by a space, and a line break being separated by 2 spaces
        }

        private void buttonOpenEncryptedText_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // Create an OpenFileDialog to allow the user to select a file.
            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"; // Set the filter to only show text files.

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                StreamReader reader = new StreamReader(openFileDialog.FileName); // Create a StreamReader to read the selected file.

                try
                {
                    while (!reader.EndOfStream)
                    {
                        encryptedLines.Add(reader.ReadLine()); // load each line of file into the list for the encrypted lines
                    }

                    reader.Close(); // close the reader after the file has been read and the message has been decrypted
                    decryptedMessage = DecryptMessage(encryptedLines, alphabetsInOrder, BuildDecryptionKey(GetChars(encryptedLines))); // decrypts the message by first building the decryption key with the frequency of the characters in the message, and then using this decryption key to decrypt the message as a whole

                    SaveFileDialog saveFileDialog = new SaveFileDialog(); // Create a SaveFileDialog to allow the user to select a location to save the file.
                    saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"; // Set the filter to only show text files.

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        StreamWriter writer = new StreamWriter(saveFileDialog.FileName); // Create a StreamWriter to write to the selected file

                        writer.WriteLine(decryptedMessage); // write the decrypted message to the file
                        writer.Close(); // close the writer after the file has been written to
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while reading the file: " + ex.Message);
                }
            }
        }
    }
}
