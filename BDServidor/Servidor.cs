using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace BDServidor
{
    public partial class Servidor : Form
    {



       


        Conexion conexion = new Conexion();
        DataSet ds = new DataSet();


        private List<StreamWriter> clientesConectados = new List<StreamWriter>();

        private readonly object lockClientes = new object();
        public Servidor()
        {
            InitializeComponent();
        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {


                int puerto = int.Parse(txtPuerto.Text);
                TcpListener listener = new TcpListener(IPAddress.Any, puerto);
                listener.Start();
                historialServidor();

                //idUsuario = usuario(txtNombre.Text, tipo);

                rtbHistorial.AppendText("Servidor iniciado en la direccion y puerto:  " + getIP() + ":" + puerto + "...\r\n");


                // Bucle infinito: El servidor nunca deja de aceptar clientes
                while (true)
                {
                    TcpClient nuevoCliente = await listener.AcceptTcpClientAsync();
                    rtbHistorial.AppendText("¡Un nuevo cliente se ha unido a la sala!\r\n");

                    // Manejamos cada cliente en una tarea en segundo plano separada
                    _ = ManejarCliente(nuevoCliente);
                }



            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
        }


        // Maneja a cada cliente mediante hilos, asi los atiende por separado
        private async Task ManejarCliente(TcpClient cliente)
        {
            NetworkStream stream = cliente.GetStream();
            StreamReader clientReader = new StreamReader(stream);
            StreamWriter clientWriter = new StreamWriter(stream) { AutoFlush = true };



            // Añadimos el nuevo cliente a nuestra lista segura
            lock (lockClientes) { clientesConectados.Add(clientWriter); }
            // el primer mensaje que llega es el nombre del cliente
            string nombreCliente = await clientReader.ReadLineAsync();
            string historial = Historial();
            clientWriter.WriteLine(historial); // envio el historial
            // el writeLine sin async es porque no necesito esperar a que se envie el historial, lo mando y ya, no necesito esperar a que se envie para seguir con el resto del codigo
            // pero puede bloquear el hilo

            try
            {
                while (cliente.Connected)
                {
                    // Escucha los mensajes de ESTE cliente en particular
                    string mensajeRecibido = await clientReader.ReadLineAsync();
                    string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    if (mensajeRecibido != null)
                    {
                        // Mostrar en la pantalla del servidor
                        rtbHistorial.Invoke((MethodInvoker)delegate
                        {
                            rtbHistorial.AppendText("[" + fecha + "] " + nombreCliente + ": " + mensajeRecibido + "\r\n");
                        });


                        DifundirMensaje("[" + fecha + "] " + nombreCliente + ": " + mensajeRecibido);
                        GuardarMensaje(nombreCliente, mensajeRecibido);

                        // Reenviar a todos los demás clientes de la sala

                    }
                    else
                    {
                        break; // Si recibe null, el cliente se desconectó
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error con un cliente, posiblemente se desconectó o falló.");
            }
            finally
            {
                // Si el cliente se desconecta, lo quitamos de la lista
                lock (lockClientes) { clientesConectados.Remove(clientWriter); }
                rtbHistorial.Invoke((MethodInvoker)delegate
                {
                    rtbHistorial.AppendText(nombreCliente + " abandonó la sala.\r\n");
                });
                cliente.Close();
            }
        }

        private async void DifundirMensaje(string mensaje)
        {
            List<StreamWriter> copiaClientes;

            // Hacemos una copia rápida de la lista por seguridad
            lock (lockClientes) { copiaClientes = new List<StreamWriter>(clientesConectados); }

            foreach (var clientWriter in copiaClientes)
            {
                try
                {
                    await clientWriter.WriteLineAsync(mensaje);
                }
                catch
                {

                }
            }
        }

        private string getIP()
        {
            string hostName = Dns.GetHostName();
            string myIP = "";
            IPHostEntry host = Dns.GetHostEntry(hostName);

            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork) // Filtra IPv4
                {
                    myIP = ip.ToString();
                    break;
                }
            }
            return myIP;
        }

        private void GuardarMensaje(string nombre, string mensaje)
        {
            try
            {
                //MessageBox.Show($"Guardando: nombre={nombre}, mensaje={mensaje}");
                string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                conexion.EjecutarComando($"INSERT INTO mensaje (nombre, contenido, fecha_hora) VALUES('{nombre}', '{mensaje}','{fecha}')");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar mensaje: " + ex.Message);
            }
        }
        private void historialServidor() {
            ds = conexion.Ejecutar("SELECT nombre, contenido, fecha_hora FROM mensaje ORDER BY fecha_hora ASC");
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                DataRow row = ds.Tables[0].Rows[i];//para no repetir lo de ds
               
                rtbHistorial.AppendText( "[" + row["fecha_hora"].ToString() + "] " + row["nombre"].ToString() + ": " + row["contenido"].ToString() + "\r\n");
               

            }

        }
        private string Historial()
        {
            ds = conexion.Ejecutar("SELECT nombre, contenido, fecha_hora FROM mensaje ORDER BY fecha_hora ASC");
            string cadena = "";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                DataRow row = ds.Tables[0].Rows[i];//para no repetir lo de ds
                // string fecha = ds.Tables[0].Rows[i]["fecha_hora"].ToString(); 
                string fecha = row["fecha_hora"].ToString();
                string nombre = row["nombre"].ToString();
                string contenido = row["contenido"].ToString();
                string renglon = "[" + fecha + "] " + nombre + ": " + contenido;

                // guardo renglon por renglon con salto de linea
                cadena = cadena + renglon + "\r\n";


            }
            return cadena;
            // regreso ya el historial al momento de manejar un cliente
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string mensaje = txtMensaje.Text;
            if (string.IsNullOrWhiteSpace(mensaje)) return;

            DifundirMensaje("Servidor: " + mensaje);
            GuardarMensaje("Servidor", mensaje);
            rtbHistorial.AppendText("Tú (Servidor): " + mensaje + "\r\n");
            txtMensaje.Clear();
        }
    }





}
