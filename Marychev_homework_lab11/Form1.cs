using System;
using System.Windows.Forms;

namespace Marychev_homework_lab11
{
    public partial class Form1 : Form
    {
        private string[] words = { "компьютер", "клавиатура", "мышка", "наушники", "микрофон" };
        private Random random = new Random();
        private int correctCount = 0;
        private int incorrectCount = 0;
        public Form1()
        {
            InitializeComponent();
            SetNewWord();
        }

        private void SetNewWord()
        {
            string word = words[random.Next(words.Length)];
            labelWord.Text = word;
            textBoxInput.Text = "";
        }
        private void textBoxInput_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string userInput = textBoxInput.Text.Trim().ToLower();
                string correctWord = labelWord.Text.ToLower();

                if (userInput == correctWord)
                {
                    correctCount++;
                    labelCorrect.Text = $"Правильных: {correctCount}";
                    MessageBox.Show("Правильно!");
                }
                else
                {
                    incorrectCount++;
                    labelIncorrect.Text = $"Неправильных: {incorrectCount}";
                    MessageBox.Show($"Неправильно! Правильное слово: {correctWord}");
                }
                SetNewWord();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}