namespace TaskManager
{
    public partial class WelcomeScreen : Form
    {
        public WelcomeScreen()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardScreen ds = new DashboardScreen();
            ds.ShowDialog(); 
        }
    }
}
