using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ListWords;

namespace GuessWord
{
    public partial class Form1: Form
    {
          int livesLeft;
          char c1Guess, c2Guess, c3Guess, c4Guess;
        int attempt = 10;
        ListWord theWord = new ListWord();

        public Form1()
        {
            InitializeComponent();
            word = theWord.GetWord();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnBack_Click_1(object sender, EventArgs e)
        {
            enterGame e1 = new enterGame();
            this.Hide();
            e1.ShowDialog();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        char[] word;
        char letter;
        private void btnGuess_Click(object sender, EventArgs e)
        {
            

            letter = Convert.ToChar(txtGuess.Text.ToUpper());

            for (int i = 0; i < word.Length; i++) 
            {

                if (i == 0 && letter.Equals(word[0]))
                {
                    txt0.Text = letter.ToString();                   
                }
               
                if (i == 1 && letter.Equals(word[1]))
                {
                    txt1.Text = letter.ToString();

                }
                if (i == 2 && letter.Equals(word[2]))
                {
                    txt2.Text = letter.ToString();

                }
                if (i == 3 && letter.Equals(word[3]))
                {
                    txt3.Text = letter.ToString();

                }
            }
            if (!letter.Equals(word[0]) && !letter.Equals(word[1]) && !letter.Equals(word[2]) && !letter.Equals(word[3]))
                {
                attempt--;
                lblText.Text = "Wrong guess, try again!\nAttemp remaining: " + attempt;
                if (attempt == 0)
                {
                    MessageBox.Show("you reach the maximum guess\nThe word is "+ new string(word));
                    Form1 form = new Form1();
                    this.Hide();
                    form.Closed += (s, args) => this.Close();
                    form.Show();
                }
            }
            txtGuess.Clear();
            if (txt0.Text != "*" && txt1.Text != "*" && txt2.Text != "*" && txt3.Text != "*")
            {
                MessageBox.Show("You guessed the word: " + new string(word));

                Form1 form = new Form1();
                this.Hide();
                form.Closed += (s, args) => this.Close();
                form.Show();

                txt0.Clear();
                txt1.Clear();
                txt2.Clear();
                txt3.Clear();
            }    
        }
    }


}
   