namespace BARTOLO_IT202NS_LABACT2_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Wire up menu and button events
            nEWPATIENTToolStripMenuItem.Click += NewPatient_Click;
            nEWDOCTORToolStripMenuItem.Click += NewDoctor_Click;
            nEWBILLINGToolStripMenuItem.Click += NewBilling_Click;
            eXITToolStripMenuItem.Click += Exit_Click;

            cASCADEToolStripMenuItem.Click += Cascade_Click;
            tILEHORIZONTALToolStripMenuItem.Click += TileHorizontal_Click;
            tILEVERTICALToolStripMenuItem.Click += TileVertical_Click;

            oPENToolStripMenuItem.Click += OpenPatient_Context_Click;
            oPENDOCTORFORMToolStripMenuItem.Click += OpenDoctor_Context_Click;
            cLOSEALLWINDOWSToolStripMenuItem.Click += CloseAllWindows_Context_Click;

            button1.Click += (s, e) => OpenPatientForm();
            button2.Click += (s, e) => OpenDoctorForm();
            button3.Click += (s, e) => OpenBillingForm();
            button4.Click += (s, e) => LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            // Intentionally left blank - individual menu items have their own handlers
        }

        private void NewPatient_Click(object? sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void NewDoctor_Click(object? sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void NewBilling_Click(object? sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void Exit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void Cascade_Click(object? sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileHorizontal_Click(object? sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void TileVertical_Click(object? sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void OpenPatient_Context_Click(object? sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void OpenDoctor_Context_Click(object? sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void CloseAllWindows_Context_Click(object? sender, EventArgs e)
        {
            foreach (var child in MdiChildren)
            {
                child.Close();
            }
        }

        private void OpenPatientForm()
        {
            var f = new Form2();
            f.MdiParent = this;
            f.Show();
        }

        private void OpenDoctorForm()
        {
            var f = new Form3();
            f.MdiParent = this;
            f.Show();
        }

        private void OpenBillingForm()
        {
            var f = new Form4();
            f.MdiParent = this;
            f.Show();
        }
    }
}
