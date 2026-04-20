using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HotelProyecto
{
    public partial class FrmLogin : MaterialForm
    {
        UsuarioDAL dal = new UsuarioDAL();
        int intentos = 0;

        public FrmLogin()
        {
            InitializeComponent();

            var manager = MaterialSkinManager.Instance;
            manager.AddFormToManage(this);
            manager.Theme = MaterialSkinManager.Themes.DARK;
            manager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800,
                Primary.BlueGrey900,
                Primary.BlueGrey500,
                Accent.LightBlue200,
                TextShade.WHITE
            );
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtPassword.Text = "";
            lblError.Visible = false;

            txtPassword.UseSystemPasswordChar = true;

            pnlCard.Left = (pnlDerecho.Width - pnlCard.Width) / 2;
            pnlCard.Top = (pnlDerecho.Height - pnlCard.Height) / 2;

            txtUsuario.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter) txtPassword.Focus();
            };
            txtPassword.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter) btnLogin_Click(null, null);
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(usuario))
            {
                MostrarError("Escribe tu nombre de usuario.");
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MostrarError("Escribe tu contraseña.");
                txtPassword.Focus();
                return;
            }

            if (intentos >= 5)
            {
                MostrarError("Cuenta bloqueada. Demasiados intentos fallidos.");
                btnLogin.Enabled = false;
                return;
            }

            btnLogin.Text = "VERIFICANDO...";
            btnLogin.Enabled = false;

            try
            {
                var sesion = dal.Login(usuario, password);

                if (sesion == null)
                {
                    intentos++;
                    int restantes = 5 - intentos;
                    MostrarError($"Usuario o contraseña incorrectos. Intentos restantes: {restantes}");
                    txtPassword.Text = "";
                    txtPassword.Focus();
                    btnLogin.Text = "INGRESAR AL SISTEMA";
                    btnLogin.Enabled = true;
                    return;
                }

                UsuarioSesion.Actual = sesion;

                var principal = new FrmPrincipal();
                principal.Show();
                this.Hide();

                principal.FormClosed += (s, ev) => this.Close();
            }
            catch (Exception ex)
            {
                MostrarError("Error de conexión: " + ex.Message);
                btnLogin.Text = "INGRESAR AL SISTEMA";
                btnLogin.Enabled = true;
            }
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        void MostrarError(string mensaje)
        {
            lblError.Text = "⚠  " + mensaje;
            lblError.Visible = true;
        }
    }
}