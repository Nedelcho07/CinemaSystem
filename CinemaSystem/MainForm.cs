using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void OpenMovieControl()
        {
            this.Controls.Clear();
            MovieControl movieControl = new MovieControl();
            this.Controls.Add(movieControl);
        }

      

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void cimenaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenMovieControl();
        }
    }
}
