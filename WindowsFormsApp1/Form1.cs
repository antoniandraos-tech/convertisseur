using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
        private void températureToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Visible = false;
        }

        private void toolStripComboBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void températureToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_Click_2(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            if (toolStripComboBox3.SelectedIndex == 0)
            {
                comboBox1.Items.Add("Celsius -> Fahrenheit");
                comboBox1.Items.Add("Fahrenheit -> Celsius");
            }
            else if (toolStripComboBox3.SelectedIndex == 1)
            {
                comboBox1.Items.Add("Kilogramme -> Gramme");
                comboBox1.Items.Add("Gramme -> Kilogramme");
            }

            comboBox1.Visible = true;
            comboBox1.SelectedIndex = 0;
        }
        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out double valeur))
            {
                label2.Text = "Entrez un nombre valide";
                return;
            }

            string conversion = comboBox1.SelectedItem?.ToString(); 
            double resultat = 0;

            if (conversion == "Celsius -> Fahrenheit")
                resultat = (valeur * 9 / 5) + 32;
            else if (conversion == "Fahrenheit -> Celsius")
                resultat = (valeur - 32) * 5 / 9;
            else if (conversion == "Kilogramme -> Gramme")
                resultat = valeur * 1000;
            else if (conversion == "Gramme -> Kilogramme")
                resultat = valeur / 1000;

            label2.Text = "Résultat : " + resultat.ToString("F2");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
    }   
}
