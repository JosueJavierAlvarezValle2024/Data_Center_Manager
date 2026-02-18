using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Ejercicio_4
{
    public partial class Form1 : Form
    {

        string rutaLogs = "logs.txt";


        string rutaServidores = "servidores.txt";
        Dictionary<string, int> indiceServers = new Dictionary<string, int>();
        int lineasInventario = 0;


        string rutaRack = "racks.dat";
        int tamanoSlot = 10;

        public Form1()
        {
            InitializeComponent();
            CargarIndice();
        }

        private void btnGuardarLog_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter(rutaLogs, true))
            {

                sw.WriteLine($"{txtUsuarioLog.Text} ingresó el {DateTime.Now}");
            }
            MessageBox.Show("Acceso registrado en la bitácora histórica.");
            txtUsuarioLog.Clear();
        }

        private void CargarIndice()
        {
            indiceServers.Clear();
            lineasInventario = 0;
            if (File.Exists(rutaServidores))
            {
                foreach (string linea in File.ReadAllLines(rutaServidores))
                {
                    string id = linea.Split(',')[0];
                    indiceServers[id] = lineasInventario;
                    lineasInventario++;
                }
            }
        }

        private void btnGuardarServer_Click(object sender, EventArgs e)
        {
            string id = txtIDServer.Text;
            if (indiceServers.ContainsKey(id)) { MessageBox.Show("Ese Tag ya existe."); return; }

            using (StreamWriter sw = new StreamWriter(rutaServidores, true))
            {
                sw.WriteLine($"{id},{txtOS.Text}");
            }
            indiceServers[id] = lineasInventario;
            lineasInventario++;
            MessageBox.Show("Servidor registrado e indexado.");
        }

        private void btnBuscarServer_Click(object sender, EventArgs e)
        {
            string id = txtIDServer.Text;
            if (indiceServers.ContainsKey(id))
            {
                int linea = indiceServers[id];
                string datos = File.ReadLines(rutaServidores).ElementAt(linea);
                lblServer.Text = $"OS: {datos.Split(',')[1]} (Línea {linea})";
            }
            else { lblServer.Text = "Servidor no encontrado."; }
        }

        private void btnActualizarSlot_Click(object sender, EventArgs e)
        {
            int slot = int.Parse(txtSlot.Text);
            long byteInicio = (slot - 1) * tamanoSlot;

            using (FileStream fs = new FileStream(rutaRack, FileMode.OpenOrCreate, FileAccess.Write))
            {
                fs.Seek(byteInicio, SeekOrigin.Begin);
                using (BinaryWriter bw = new BinaryWriter(fs))
                {

                    string estadoFijo = txtEstadoSlot.Text.PadRight(tamanoSlot).Substring(0, tamanoSlot);
                    bw.Write(Encoding.ASCII.GetBytes(estadoFijo));
                }
            }
            MessageBox.Show($"Slot {slot} actualizado.");
        }

        private void btnVerSlot_Click(object sender, EventArgs e)
        {
            int slot = int.Parse(txtSlot.Text);
            long byteInicio = (slot - 1) * tamanoSlot;

            using (FileStream fs = new FileStream(rutaRack, FileMode.OpenOrCreate, FileAccess.Read))
            {
                if (byteInicio >= fs.Length) { lblRack.Text = "Slot Vacío"; return; }

                fs.Seek(byteInicio, SeekOrigin.Begin);
                using (BinaryReader br = new BinaryReader(fs))
                {
                    string estado = Encoding.ASCII.GetString(br.ReadBytes(tamanoSlot)).Trim();
                    lblRack.Text = $"Estado: {estado}";
                }
            }
        }
    }
}
