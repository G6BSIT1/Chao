namespace Chao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Student_Registration addForm = new Student_Registration();
            addForm.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Student_List listForm = new Student_List();
            listForm.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student_Registration studentRegistration = new Student_Registration();
            studentRegistration.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
           Student_List studentList = new Student_List();
            studentList.Show();
        }
    }
}
