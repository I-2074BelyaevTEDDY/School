using System.Data;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;



namespace School

{
    public partial class FormDataSchool : Form
    {

        public FormDataSchool()
        {
            InitializeComponent();
        }
        DataOperations clsDataOperations = new DataOperations();

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void FormDataSchool_Load_1(object sender, EventArgs e)
        {
            GetData("");

        }

        private void button3_Click(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {
            clsDataOperations.SavaAll();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
           GetData("where Name like " + "'%" + txtFind.Text + "%'");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            GetData("");
        }
        BindingSource bindingSource = new BindingSource();
        void GetData(string Condetion)
        {
            bindingSource.DataSource = clsDataOperations.GetData("Select * from Students " + Condetion);
            txtBindingCounter.Text = $"{1} from {BindingSource.Count}";
            //Data Grind
            dgvStudents.DataSourse = bindingSource;

            txt.Binding


        }
        
            
        

    }
}
