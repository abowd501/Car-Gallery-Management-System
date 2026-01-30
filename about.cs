using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Wi
{
    public partial class about : Form
    {
        public about()
        {
            InitializeComponent();
        }

        private void about_Load(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");

            con.Open();
            string cm = "select user_id,username from users";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataAdapter da = new SqlDataAdapter(tru);
            DataTable dt = new DataTable();
            da.Fill(dt);
            this.dataGridView1.DataSource = dt;

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            panel1.Controls.Clear();
            adduser m = new adduser();
            m.TopLevel = false;
            panel1.Controls.Add(m);
            m.Show();
        }
    }
}
