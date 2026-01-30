using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Data.SqlClient; 

namespace Wi
{
    public partial class Form1 : Form
    {
        


        public Form1()
        {
            InitializeComponent();

            //login.log po = new login.log();
           //string id= po.id();
           // string usn = po.usrname().ToString();
          //  label1.Text = usu;
        }
       SqlConnection con = new SqlConnection(@"Data Source = LAPTOP-7SQV0VSN; Initial Catalog = Cars; Integrated Security = True");
        private void Form1_Load(object sender, EventArgs e)
        {
            panel4.Controls.Clear();
            home m = new home();
            m.TopLevel = false;
            panel4.Controls.Add(m);
            m.Show();

            var y = Application.OpenForms["login"] as login;
            
            //----------------------------

            //login.log po = new login.log();
            //string id = po.id();
            //label1.Text = po.usrname()+"/"+po.id();



        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel4.Controls.Clear();
            main m = new main();
            m.TopLevel = false;
            panel4.Controls.Add(m);
            m.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
            Application.Exit();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel4.Controls.Clear();
            home m = new home();
            m.TopLevel = false;
            panel4.Controls.Add(m);
            m.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel4.Controls.Clear();
            secon m = new secon();
            m.TopLevel = false;
            panel4.Controls.Add(m);
            m.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel4.Controls.Clear();
            rebort m = new rebort();
            m.TopLevel = false;
            panel4.Controls.Add(m);
            m.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel4.Controls.Clear();
            about m = new about();
            m.TopLevel = false;
            panel4.Controls.Add(m);
            m.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            login fo = new login();
            fo.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            button1.FlatAppearance.BorderSize = 1;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.BorderSize = 0;
        }

        private void button2_MouseClick(object sender, MouseEventArgs e)
        {
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.BorderSize = 1;
            button3.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.BorderSize = 0;
        }

        private void button3_MouseClick(object sender, MouseEventArgs e)
        {
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.BorderSize = 1;
            button4.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.BorderSize = 0;
        }

        private void button4_MouseClick(object sender, MouseEventArgs e)
        {
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.BorderSize = 1;
            button5.FlatAppearance.BorderSize = 0;
        }

        private void button5_MouseClick(object sender, MouseEventArgs e)
        {
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.BorderSize = 1;
        }

        private void button8_Click(object sender, EventArgs e)
        {
           
          
        }
    }
}
