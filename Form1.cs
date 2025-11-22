using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double quiz1 = Convert.ToDouble(txtQuiz1.Text);
            double quiz2 = Convert.ToDouble(txtQuiz2.Text);
            double quiz3 = Convert.ToDouble(txtQuiz3.Text);

            double total = quiz1 + quiz2 + quiz3;

            double avarage = total / 3;

            txtTotal.Text = total.ToString("F2");
             txtAverage.Text = average.ToString("F2");
             txtquiext = GetLetterGrade(average);
         }
         private bool ValidateInputs()
         {
             bool isValid = true;
            
             ValidateQuiz(txtQuiz1, "Quiz1", ref isValid);
             ValidateQuiz(txtQuiz2, "Quiz2", ref isValid);
             ValidateQuiz(txtQuiz3, "Quiz3", ref isValid);
             return isValid;
         }
         private void ValidateQuiz(TextBox textBox, string fieldName, ref bool isValid)
         {
             if (!double.TryParse(txtQuiz.Text double score) || score < 0 || score > 100)
             {
                 
             }
         }
         private string GetLetterGrade(double average)
         {
             return average switch
             {
                 >= 90 => "A (Excellent)",
                 >= 80 => "B (Good)",
                 >= 70 => "C (Average)",
                 >= 60 => "D (Below Average)",
                 _ => "F (Fail)";
             }
         private void btnReset_Click(object sender, EventArgs e)
         {




        }
    }
}
