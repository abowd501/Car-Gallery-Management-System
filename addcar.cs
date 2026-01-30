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
    public partial class addcar : Form
    {
        public addcar()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            main m = new main();
            m.TopLevel = false;
            panel1.Controls.Add(m);
            m.Show();
        }
        private void cas()
        {
           


        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox5.Text == "" ||  textBox2.Text == "" || textBox3.Text == "" )
            {
                MessageBox.Show("plese enter any information");
            }
            else
            { 

            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True ");
            con.Open();
            string qury = "insert into car(carname,model,num_shasy,price) values('"+ textBox2.Text + "','"+ textBox5.Text + "','"+ textBox3.Text + "','"+ textBox4.Text + "')";
            SqlCommand cm = new SqlCommand(qury,con);
            cm.BeginExecuteNonQuery();
            load();
            MessageBox.Show("sucsssiflly inserttion");
            
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            con.Close();
                
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
        public void load()
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "select * from Car";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataAdapter da = new SqlDataAdapter(tru);
            DataTable dt = new DataTable();
            da.Fill(dt);
            this.dataGridView1.DataSource = dt;
            con.Close();

        }
        private void addcar_Load(object sender, EventArgs e)
        {
            load();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox5.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "delete  from Car where car_id=" + dataGridView1.SelectedRows[0].Cells[0].Value.ToString() + ";";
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
            string cm = "update car set  carname= '" + textBox2.Text + "' ,model= '" + textBox5.Text + "' ,num_shasy='" + textBox3.Text + "' ,price='" + textBox4.Text + "' where car_id='"+dataGridView1.SelectedRows[0].Cells[0].Value.ToString()+"' ";
            SqlCommand tru = new SqlCommand(cm, con);
            tru.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("sucsssiflly update");
            
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            load();
        }
    }
}
