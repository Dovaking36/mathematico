using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mathematico
{
    public partial class FormRules : Form
    {
        public FormRules()
        {
            InitializeComponent();
            WriteText();
        }

        void WriteText()
        {
            string path = Path.Combine(Application.StartupPath, "Rules.html");
            webBrowser1.Navigate(path);
        }
    }
}
