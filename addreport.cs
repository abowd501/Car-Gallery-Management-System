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
    public partial class addreport : Form
    {
        public addreport()
        {
            InitializeComponent();
        }
        private void f_com()
        {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "select car_id from car";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataReader da = tru.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("car_id", typeof(int));
            dt.Load(da);
            comboBox1.ValueMember = "car_id";
            comboBox1.DataSource = dt;


            con.Close();
        }
        private void c_com()
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");

            con.Open();
            string cm = "select cus_id from Custmer1";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataReader da = tru.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("cus_id", typeof(int));
            dt.Load(da);
            comboBox2.ValueMember = "cus_id";
            comboBox2.DataSource = dt;

            con.Close();
        }
        private void fech_com()
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");

            con.Open();
            string cm = "select * from Custmer1 where cus_id='" + comboBox2.SelectedValue.ToString() + "'";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataAdapter da = new SqlDataAdapter(tru);
            DataTable dt = new DataTable();
            dt.Columns.Add("id_name", typeof(int));
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                textBox5.Text = dr["cus_name"].ToString();
            }
            comboBox2.ValueMember = "cus_id";
            comboBox2.DataSource = dt;

            con.Close();
        }
 
        public void load()
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "select * from report2";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataAdapter da = new SqlDataAdapter(tru);
            DataTable dt = new DataTable();
            da.Fill(dt);
            this.dataGridView1.DataSource = dt;
            con.Close();

        }
        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            rebort m = new rebort();
            m.TopLevel = false;
            panel1.Controls.Add(m);
            m.Show();
        }

        private void addreport_Load(object sender, EventArgs e)
        {
            f_com();
            c_com();
            load();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DateTime ds= DateTime.Parse( dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
            textBox5.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            dateTimePicker1.Value = ds;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            fech_com();
        }
        public void car(string id)
        {
            int iid = int.Parse(id);
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "select carname ,price from car where car_id='"+iid+"' ";
            SqlCommand tru = new SqlCommand(cm, con);
            SqlDataAdapter da = new SqlDataAdapter(tru);
            DataTable dt = new DataTable();
            da.Fill(dt);
            this.textBox1.Text= dt.Rows[0][0].ToString();
            this.textBox2.Text = dt.Rows[0][1].ToString();
            con.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string t_box1 =textBox1.Text ;
            string t_box2 = textBox2.Text;
            string t_box3 = textBox5.Text;
            string date = dateTimePicker1.Value.Year.ToString();
            string dat = dateTimePicker1.Value.Month.ToString();
            string dat2 = dateTimePicker1.Value.Day.ToString();
            string dat3 = dat2 + "/" + dat + "/" + date;
            
             
            if (textBox5.Text == "")
            {
                MessageBox.Show("plese enter any information" );
            }
            else
            {
                SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
                conn.Open();
                string qur = "insert into report2(name_car,name_customer,date,price) values('" + t_box1 + "' ,'" + t_box3 + "','"+dat3+"' ,'"+t_box2+"')";
             
                SqlCommand cm = new SqlCommand(qur, conn);
                cm.BeginExecuteNonQuery();
                load();
                MessageBox.Show("sucsssiflly inserttion" + conn.State);
                

                
                conn.Close();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string com = comboBox1.SelectedValue.ToString();
            car(com);
        }

     

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-7SQV0VSN;Initial Catalog=Cars;Integrated Security=True");
            con.Open();
            string cm = "delete  from report2 where rep_id=" + dataGridView1.SelectedRows[0].Cells[0].Value.ToString() + ";";
            SqlCommand tru = new SqlCommand(cm, con);
            tru.ExecuteNonQuery();
            load();
            MessageBox.Show("sucsssiflly delete");

            textBox2.Clear();
            textBox1.Clear();
            textBox5.Clear();
            con.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}