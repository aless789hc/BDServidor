using System.Data;
using System.Net.Sockets;

namespace BDServidor
{
    public partial class Form1 : Form
    {
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;

        string nomb;
        string tipo;
        private int idUsuario;



        private List<StreamWriter> clientesConectados = new List<StreamWriter>();

        private readonly object lockClientes = new object();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Servidor servidor = new Servidor();
            servidor.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            cliente.Show();
        }
    }
}
