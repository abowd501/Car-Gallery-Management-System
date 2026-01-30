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
    public partial class addcost : Form
    {
        public addcost()
        {
            InitializeComponent();
        }
        public void delet()
        {
            
        }
        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
        }

        public void load()
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "select * from Custmer1";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataAdapter da = new SqlDataAdapter(tru);
            DataTable dt = new DataTable();
            da.Fill(dt);
            this.dataGridView1.DataSource = dt;
            con.Close();

        }
        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox5.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("plese enter any information");
            }
            else
            {
                SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True ");
                con.Open();
                string qury = "insert into Custmer1( cus_name,cus_add,phone) values('" + textBox2.Text + "','" + textBox5.Text + "','" + textBox3.Text + "')";
                SqlCommand cm = new SqlCommand(qury, con);
                cm.BeginExecuteNonQuery();
                load();
                MessageBox.Show("sucsssiflly inserttion" + con.State);
                
                textBox2.Clear();
                textBox3.Clear();
                textBox5.Clear();
                con.Close();
                
        }
        }

        private void addcost_Load_1(object sender, EventArgs e)
        {
            load();

        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            secon m = new secon();
            m.TopLevel = false;
            panel1.Controls.Add(m);
            m.Show();


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox5.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "delete  from Custmer1 where cus_id=" + dataGridView1.SelectedRows[0].Cells[0].Value.ToString() + ";";
            SqlCommand tru = new SqlCommand(cm, con);
            tru.ExecuteNonQuery();
            load();
            MessageBox.Show("sucsssiflly delete");
            
            textBox2.Clear();
            textBox3.Clear();
            textBox5.Clear();
            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "update Custmer1 set cus_name= '" + textBox2.Text + "' ,cus_add= '" + textBox5.Text + "' ,phone='" + textBox3.Text + "' where cus_id='" + dataGridView1.SelectedRows[0].Cells[0].Value.ToString() + "' ";
            SqlCommand tru = new SqlCommand(cm, con);
            tru.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("sucsssiflly update");
            
            textBox2.Clear();
            textBox3.Clear();
            textBox5.Clear();
            load();
        }
    }
}
