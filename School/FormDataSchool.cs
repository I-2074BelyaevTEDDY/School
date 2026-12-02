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
            var _con = new SqlConnection("TrustServerCertificate=True;"+
                "Integrated Security = True;"+
                "Persist Security Info = False;"+
                "User ID = 25301006;"+
                "Initial Catalog = ArtyomBelyaev School;"+
                "Data Source = KLABSQLW19S1,49172");
            var _adapter = new SqlDataAdapter("Select * from Students", _con);
            var _dt = new DataTable();
            _con.Open();
            _adapter.Fill( _dt );
            dgvStudents.DataSource = _dt;

        }

    }
}
