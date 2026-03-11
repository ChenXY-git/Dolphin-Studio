using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Dolphin_Studio
{
    public partial class About : Form
    {
        public static About Instance = null;
        public Main mF_Main;
        public About(Main mF_Main)
        {
            InitializeComponent();
            this.mF_Main = mF_Main;
        }

        private void About_Load(object sender, EventArgs e)
        {

        }

        private void About_FormClosed(object sender, FormClosedEventArgs e)
        {
            Instance = null;
        }
    }
}
