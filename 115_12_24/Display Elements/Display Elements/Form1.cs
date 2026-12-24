using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Display_Elements
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getNamesButton_Click(object sender, EventArgs e)
        {
            // Create an array to hold three strings.
            const int SIZE = 3;
            string[] names = new string[SIZE];
            TextBox[] inputNames = new TextBox[SIZE] {name1TextBox, name2TextBox, name3TextBox};


            // Get the names.
            //names[0] = name1TextBox.Text;
            //names[1] = name2TextBox.Text;
            //names[2] = name3TextBox.Text;
            for (int index = 0; index < SIZE; index++)
            {
                names[index] = inputNames[index].Text;
            }

            // Display the names.
            //MessageBox.Show(names[0]);
            //MessageBox.Show(names[1]);
            //MessageBox.Show(names[2]);
            for (int index = 0; index < SIZE; index++)
            {
                MessageBox.Show(names[index]);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
