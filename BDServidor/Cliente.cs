using System.Net.Sockets;

namespace BDServidor
{
    public partial class Cliente : Form
    {
        private TcpClient cliente;
        private StreamReader reader;
        private StreamWriter writer;
        public Cliente()
        {
            InitializeComponent();
        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                //valido que pongo un nombre, si no, no me dejo conectar
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Ingresa tu nombre.");
                    return;
                }

                string ip = txtIP.Text;
                int port = int.Parse(txtPuerto.Text);

                cliente = new TcpClient();
                rtbHistorial.AppendText("Conectando al servidor...\r\n");


                await cliente.ConnectAsync(ip, port);
                rtbHistorial.AppendText("¡Conectado a la sala!\r\n");



                NetworkStream stream = cliente.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                // mando el nombre al servidor asi como mando el mensaje
                // lo mando aqui para no estarlo guardando cada vez que mando oun mensaje
                await writer.WriteLineAsync(txtNombre.Text.Trim());
                _ = RecibirMensajes();


            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
        }

        private async Task RecibirMensajes()
        {
            try
            {
                while (cliente != null && cliente.Connected)
                {
                    string mensajeRecibido = await reader.ReadLineAsync();
                    if (mensajeRecibido != null)
                    {
                        // if (!mensajeRecibido.StartsWith(txtNombre.Text + ":"))
                        // ignora los mensajes que yo mismo envío, para no mostrar "Tú: mensaje" y luego "Nombre: mensaje" otra vez
                        //{
                        rtbHistorial.Invoke((MethodInvoker)delegate
                    {
                        rtbHistorial.AppendText(mensajeRecibido + "\r\n");
                    });
                        // }

                    }
                }


            }
            catch (Exception)
            {
                rtbHistorial.Invoke((MethodInvoker)delegate
                {
                    rtbHistorial.AppendText("Cliente Desconectado \n");
                });
            }
        }

        private void ConfigurarStreams()
        {
            NetworkStream stream = cliente.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
        }

        private async void btnEnviar_Click_1(object sender, EventArgs e)
        {
            string mensaje = txtMensaje.Text;
            //string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if (string.IsNullOrWhiteSpace(mensaje) | string.IsNullOrEmpty(txtIP.Text) | string.IsNullOrEmpty(txtPuerto.Text)) return;

            try
            {

                // Si soy cliente, le mando mi mensaje al servidor (y él se encargará de repartirlo)

                await writer.WriteLineAsync(mensaje);

                //rtbHistorial.AppendText("[" + fecha + "] Tú: " + mensaje + "\r\n");

                txtMensaje.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar: " + ex.Message);
            }
        }

        private void Cliente_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (cliente != null)
            {
                cliente.Close();
            }
        }
    }
}
