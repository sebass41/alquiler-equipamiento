using Gestores;
using Entidades;
using WinFormsApp1;

namespace Guid
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void lblCorreo_Click(object sender, EventArgs e)
        {

        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtEmail.Text))
                MessageBox.Show("El correo es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            if (string.IsNullOrEmpty(TxtContrasenia.Text))
                MessageBox.Show("La contraseña es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            try
            {
                GestorUsuario gestor = new GestorUsuario();
                Usuario usuario = gestor.Login(TxtEmail.Text, TxtContrasenia.Text);

                switch (usuario.TipoUsuario)
                {
                    case "ADMINISTRADOR":
                        FrmMainAdmin menuAdmin = new FrmMainAdmin();
                        menuAdmin.Show();
                        this.Hide();
                        break;
                    case "ENCARGADO":
                        FrmMainEncargado menuEncargado = new FrmMainEncargado();
                        menuEncargado.Show();
                        this.Hide();
                        break;
                    default:
                        MessageBox.Show("Tipo de usuario no reconocido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}