using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms;


namespace form1
{
    public partial class frm1 : Form
    {
        public frm1()
        {
            InitializeComponent();

            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 30000; // هر ۳۰ ثانیه
            t.Tick += (s, e) =>
            {
                System.IO.File.WriteAllText("m.txt", textBox1.Text);
            };
            t.Start();

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {

            OpenFileDialog openfile = new OpenFileDialog();
            openfile.Filter = "text files(*.text)|*.txt|All files(*.*)|*.*";
            if (openfile.ShowDialog() == DialogResult.OK) ;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("want to exit", "Exit", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog savedialog = new SaveFileDialog();
            savedialog.Filter = "text files(*.text)|*.txt|All files(*.*)|*.*";
            if (savedialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(savedialog.FileName, textBox1.Text);
                this.Text = savedialog.FileName;
            }
        }

        private void saveAzToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog az = new SaveFileDialog();
            az.Filter = "text files(*.text)|*.txt|All files(*.*)|*.*";
            if (az.ShowDialog() == DialogResult.OK)
            {
                {
                    System.IO.File.WriteAllText(az.FileName, textBox1.Text);
                    MessageBox.Show("file save");
                }
            }
        }
    }
}