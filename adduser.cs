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
    public partial class adduser : Form
    {
        public adduser()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            panel1.Controls.Clear();
            about m = new about();
            m.TopLevel = false;
            panel1.Controls.Add(m);
            m.Show();
        }
        public void load()
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "select * from users";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataAdapter da = new SqlDataAdapter(tru);
            DataTable dt = new DataTable();
            da.Fill(dt);
            this.dataGridView1.DataSource = dt;
           
            con.Close();

        }

        private void adduser_Load(object sender, EventArgs e)
        {
            load();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox1.Text == "")
            {
                MessageBox.Show("plese enter any information");
            }
            else
            {

                SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True ");
                con.Open();
                string qury = "insert into users(username,password) values('" + textBox2.Text + "','" + textBox3.Text + "')";
                SqlCommand cm = new SqlCommand(qury, con);
                cm.BeginExecuteNonQuery();
                load();
                MessageBox.Show("sucsssiflly inserttion");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

  
                con.Close();

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
           
        }
    }
}
