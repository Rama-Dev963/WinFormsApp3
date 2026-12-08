namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        enum Colors
        {
            black,
            red,
            green,
            yellow,
            blue,
            magenta,
            cyan,
            white
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //this.BackColor = Color.Black;
            checkedListBox1.CheckOnClick = true; // التحديد بضغطة واحدة
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int choice = 0;

            if (checkedListBox1.GetItemChecked(0)) choice += 1;
            if (checkedListBox1.GetItemChecked(1)) choice += 2;
            if (checkedListBox1.GetItemChecked(2)) choice += 4;

            switch ((Colors)choice)
            {
                case Colors.black:
                    this.BackColor = System.Drawing.Color.Black;
                    break;
                case Colors.red:
                    this.BackColor = System.Drawing.Color.Red;
                    break;
                case Colors.green:
                    this.BackColor = System.Drawing.Color.Green;
                    break;
                case Colors.yellow:
                    this.BackColor = System.Drawing.Color.Yellow;
                    break;
                case Colors.blue:
                    this.BackColor = System.Drawing.Color.Blue;
                    break;
                case Colors.magenta:
                    this.BackColor = System.Drawing.Color.Magenta;
                    break;
                case Colors.cyan:
                    this.BackColor = System.Drawing.Color.Cyan;
                    break;
                case Colors.white:
                    this.BackColor = System.Drawing.Color.White;
                    break;
            }
        }
    }
}
