using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Chao
{
    public partial class Student_Registration : Form
    {
        public Student_Registration()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Student_Registration_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFile.FileName;
                pictureBox1.Image = Image.FromFile(imagePath);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string FirstName = textBox1.Text.Trim();
            string LastName = textBox2.Text.Trim();
            string MiddleInitial = textBox3.Text.Trim();
            string Birthdate = dateTimePicker1.Value.ToShortDateString();
            string Gender = comboBox1.Text;
            string Address = textBox4.Text.Trim();
            string Course = comboBox2.Text;
            string Year = textBox5.Text.Trim();

            if (FirstName == "" || LastName == "" || MiddleInitial == "" || Gender == "" || Address == "" || Course == "" || Year == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            MessageBox.Show("Student Registered Successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
