namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.Black; // الشاشة سوداء في البداية
            checkedListBox1.CheckOnClick = true; // التحديد بضغطة واحدة

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int r = checkedListBox1.GetItemChecked(0) ? 255 : 0; // Red
            int g = checkedListBox1.GetItemChecked(1) ? 255 : 0; // Green
            int b = checkedListBox1.GetItemChecked(2) ? 255 : 0; // Blue

            this.BackColor = Color.FromArgb(r, g, b);
        }
    }
}
