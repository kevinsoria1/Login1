using System;
using System.Collections.Generic;
using System.IO;                // Necesario para archivos
using System.Windows.Forms;
using System.Xml.Serialization; // Necesario para guardar en XML

namespace Login1
{
    public partial class Form1 : Form
    {
        // Lista donde guardamos los usuarios en memoria
        private static List<Usuario> listaUsuarios = new List<Usuario>();

        public Form1()
        {
            InitializeComponent();
            CargarUsuariosXML(); // Al abrir la app, recuperamos los datos
        }

        // =======================================================
        //              SISTEMA DE GUARDADO (XML)
        // =======================================================

        private void GuardarUsuariosXML()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Usuario>));
                using (TextWriter writer = new StreamWriter("usuarios.xml"))
                {
                    serializer.Serialize(writer, listaUsuarios);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar datos: " + ex.Message);
            }
        }

        private void CargarUsuariosXML()
        {
            try
            {
                if (File.Exists("usuarios.xml"))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Usuario>));
                    using (FileStream stream = new FileStream("usuarios.xml", FileMode.Open))
                    {
                        listaUsuarios = (List<Usuario>)serializer.Deserialize(stream);
                    }
                }
                else
                {
                    // Usuarios por defecto si no existe el archivo
                    listaUsuarios.Add(new Usuario("admin", "1234"));
                    GuardarUsuariosXML(); // Creamos el archivo
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        // =======================================================
        //            LÓGICA DE INICIO DE SESIÓN
        // =======================================================

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string u = textBox1.Text.Trim();
            string p = textBox2.Text.Trim();

            // TC04: Validación de campos vacíos
            if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
            {
                MessageBox.Show("Por favor, introduzca usuario y contraseña.", "Fippy Games", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Buscamos el usuario en la lista
            Usuario usuario = listaUsuarios.Find(x => x.Username == u);

            // TC03: El usuario no existe
            if (usuario == null)
            {
                MessageBox.Show("El usuario introducido no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- COMPROBACIÓN DE BLOQUEO (TC06 Extendido) ---
            if (usuario.IntentosFallidos >= 3)
            {
                // Calculamos cuánto tiempo ha pasado desde que se bloqueó
                TimeSpan tiempoPasado = DateTime.Now - usuario.FechaBloqueo;

                // Si han pasado MENOS de 30 segundos...
                if (tiempoPasado.TotalSeconds < 30)
                {
                    int segundosRestantes = 30 - (int)tiempoPasado.TotalSeconds;
                    MessageBox.Show($"Usuario bloqueado temporalmente. Inténtalo de nuevo en {segundosRestantes} segundos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return; // IMPORTANTE: Nos salimos, no comprobamos la contraseña
                }
                else
                {
                    // Si ya pasaron los 30 segundos, perdonamos al usuario
                    usuario.IntentosFallidos = 0;
                    usuario.FechaBloqueo = DateTime.MinValue;
                    GuardarUsuariosXML(); // Guardamos el perdón
                }
            }

            // --- COMPROBACIÓN DE CONTRASEÑA ---
            if (usuario.Password == p)
            {
                // TC01: Login Exitoso
                usuario.IntentosFallidos = 0; // Reiniciamos contador de fallos a 0
                GuardarUsuariosXML();

                Form2 menu = new Form2(usuario.Username, this);
                menu.Show();
                this.Hide();

                // Limpiamos las cajas de texto
                textBox1.Clear();
                textBox2.Clear();
            }
            else
            {
                // TC02: Contraseña Incorrecta
                usuario.IntentosFallidos++; // Sumamos un fallo

                if (usuario.IntentosFallidos >= 3)
                {
                    // TC06: Se acaba de cumplir el límite AHORA MISMO
                    usuario.FechaBloqueo = DateTime.Now; // Guardamos la hora del bloqueo
                    GuardarUsuariosXML();
                    MessageBox.Show("Has fallado 3 veces seguidas. Usuario bloqueado por 30 segundos.", "Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    // Aún tiene intentos
                    GuardarUsuariosXML();
                    int restantes = 3 - usuario.IntentosFallidos;
                    MessageBox.Show($"La contraseña no es correcta. Te quedan {restantes} intentos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =======================================================
        //            LÓGICA DE REGISTRO
        // =======================================================

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            string u = textBox1.Text.Trim();
            string p = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
            {
                MessageBox.Show("Introduce usuario y contraseña para registrarse.");
                return;
            }

            if (listaUsuarios.Exists(x => x.Username == u))
            {
                MessageBox.Show("El usuario ya existe en Fippy Games.");
                return;
            }

            // Creamos el nuevo usuario y lo guardamos
            listaUsuarios.Add(new Usuario(u, p));
            GuardarUsuariosXML();

            MessageBox.Show($"¡Cuenta creada! Bienvenido, {u}.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            textBox1.Clear();
            textBox2.Clear();
        }

        // =======================================================
        //            BOTÓN SALIR
        // =======================================================

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}