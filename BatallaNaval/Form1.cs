using BatallaNaval.Services;

namespace BatallaNaval
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private BatallaService service;
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                service = new();
                service.OnLog += AgregarLog;
                service.Iniciar();

                btnIniciar.Enabled = false;
                btnDetener.Enabled = true;
                lblEstado.Text = $"Servidior Iniciado";
                lblEstado.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {

                AgregarLog($"Error al iniciar: {ex.Message}");
            }
        }

        private void AgregarLog(string mensaje)
        {
            if (lstLog.InvokeRequired)
            {
                lstLog.Invoke(new Action(() => AgregarLog(mensaje)));
                return;
            }

            lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {mensaje}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            try
            {
                service.Detener();
                btnIniciar.Enabled = true;
                btnDetener.Enabled = false;
                lblEstado.Text = "Servidor detenido";
                lblEstado.ForeColor = System.Drawing.Color.Red;
                AgregarLog("Servidor detenido");
            }
            catch (Exception ex)
            {

                AgregarLog($"Error al detener: {ex.Message}");
            }
        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }
    }
}
