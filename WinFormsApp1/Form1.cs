using NetCoreDatos.Repositories;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            RepositorySalas data = new RepositorySalas();
            List<string> nombres = await data.MostrarNombresSalasAsync();
            foreach (string nombre in nombres)
            {
                listBox1.Items.Add(nombre);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
