using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BDServidor
{
    internal class Conexion
    {
        string connStr = "server=127.0.0.1;port=3307;user=ales;password=ales123;database=db_chats;";
        MySqlConnection conec;

        private void Conectar()
        {
            try
            {
                conec = new MySqlConnection(connStr);
                conec.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void Desconectar()
        {
            try
            {
                if (conec != null)
                    conec.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public DataSet Ejecutar(string sql)
        {
            try
            {
                Conectar();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conec);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }

        public bool EjecutarComando(string sql)
        {
            try
            {
                Conectar();
                MySqlCommand cmd = new MySqlCommand(sql, conec);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error EjecutarComando: " + ex.Message);
                return false;
            }
        }
    }
}
