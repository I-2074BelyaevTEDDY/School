using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.Metadata.Ecma335;
namespace School
{
    internal class DataOperations
    {
        SqlConnection _con = new SqlConnection("TrustServerCertificate=True;" +
        "Integrated Security = True;" +
        "Persist Security Info = False;" +
        "User ID = 25301006;" +
        "Initial Catalog = ArtyomBelyaev School;" +
        "Data Source = KLABSQLW19S1,49172");
        SqlDataAdapter _adapter;
        DataTable _dt;
        //Select * from Students


        private void GenerationCommand(string SelectCommand)
        {
            _adapter = new SqlDataAdapter(SelectCommand, _con);
            if (_con.State != ConnectionState.Open) 
            _con.Open();
            SqlCommandBuilder _cmdBuilder = new SqlCommandBuilder(_adapter);
            _adapter.DeleteCommand = _cmdBuilder.GetDeleteCommand(true);
            _adapter.InsertCommand = _cmdBuilder.GetInsertCommand(true);
            _adapter.UpdateCommand = _cmdBuilder.GetUpdateCommand(true);
        }

        public DataTable GetData(string SelectCommand)
        {
            GenerationCommand(SelectCommand);
            _dt = new DataTable();
            _adapter.Fill(_dt);
            return _dt;

        }
        public int SavaAll(){
        var affectedRows = _adapter.Update(_dt);
            return affectedRows;
        }
    }
}
