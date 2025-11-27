using Login1;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Login1
{
    public partial class Form2 : Form
    {
        private Form1 loginOriginal;

        // Variable para controlar si volvemos al login o cerramos todo
        private bool cerrandoSesion = false;

        public Form2()
        {
            InitializeComponent();
        }

        // CONSTRUCTOR QUE RECIBE EL USUARIO
        public Form2(string usuario, Form1 login)
        {
            InitializeComponent();
            this.loginOriginal = login;

            // 1. Asignamos el nombre al botón VISUAL del usuario
            if (btnUsuario != null)
            {
                btnUsuario.Text = "👤 " + usuario.ToUpper();
            }
        }

        // --- BOTÓN CERRAR SESIÓN (El Rojo) ---
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres cerrar sesión?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                cerrandoSesion = true; // Marcamos que queremos volver al login
                this.Close();
            }
        }

        // --- BOTÓN X (Cerrar App) ---
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Cierra todo
        }

        // --- GESTIÓN DEL CIERRE ---
        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cerrandoSesion)
            {
                // Si pulsamos "Cerrar Sesión", volvemos al Form1 (Login)
                loginOriginal.Show();
            }
            else
            {
                // Si pulsamos la X o Alt+F4, cerramos la app completa
                Application.Exit();
            }
        }
    }
}