namespace hafta14_ornek4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        Class1 islem = new Class1();
        private void button1_Click(object sender, EventArgs e)
        {
            
            int uzunluk = islem.UzunlukBul(textBox1.Text);
            label1.Text = uzunluk.ToString() + " karakter uzunlugundadir";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text= islem.Birlestir(textBox1.Text,textBox2.Text);
            
        }
    }
}
