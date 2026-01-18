using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CinemaSystem.Model;

namespace CinemaSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var context = new CinemaContext())
            {
                var user = context.Users
                    .FirstOrDefault(u => u.Username == txtUser.Text
                                      && u.Password == txtPass.Text);

                if (user != null)
                {
                    MainForm main = new MainForm();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Грешно име или парола");
                }
            }
        }
    }
}
