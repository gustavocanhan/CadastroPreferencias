namespace CadastroPreferencias
{
    public partial class Frm_TelaInicial : Form
    {
        public Frm_TelaInicial()
        {
            InitializeComponent();
        }

        private void Btn_Adicionar_Click(object sender, EventArgs e)
        {
            bool nomeVazio = VerificarNome();
            bool preferenciasSelecionadas = VerificarPreferencias();

            if (nomeVazio)
            {
                Lbl_Status.Text = "Preencha o nome";
                Txt_Nome.Focus();
                return;
            }

            if (!preferenciasSelecionadas)
            {
                Lbl_Status.Text = "Selecione pelo menos uma preferência";
                return;
            }

            string nome = Txt_Nome.Text.Trim();

            string linha = $"{nome} - Preferências: {string.Join(", ", ListaPreferencias())}";

            Lst_Usuarios.Items.Add(linha);

            Lbl_Status.Text = "Usuário adicionado com sucesso!";

            LimparEntrada();

        }

        private bool VerificarNome()
        {
            string nome = Txt_Nome.Text.Trim();
            return string.IsNullOrEmpty(nome);
        }

        private bool VerificarPreferencias()
        {
            bool email = Chk_Email.Checked;
            bool sms = Chk_SMS.Checked;
            bool whatsApp = Chk_WhatsApp.Checked;

            return email || sms || whatsApp;
        }

        private List<string> ListaPreferencias()
        {
            List<string> preferencias = new List<string>();

            if (Chk_Email.Checked)
            {
                preferencias.Add("Email");
            }

            if (Chk_SMS.Checked)
            {
                preferencias.Add("SMS");
            }

            if (Chk_WhatsApp.Checked)
            {
                preferencias.Add("WhatsApp");
            }

            return preferencias;
        }

        private void Btn_LimparTudo_Click(object sender, EventArgs e)
        {
            LimparEntrada();
            Lst_Usuarios.Items.Clear();
        }

        private void LimparEntrada()
        {
            Txt_Nome.Clear();
            Chk_Email.Checked = false;
            Chk_SMS.Checked = false;
            Chk_WhatsApp.Checked = false;
            Lbl_Status.Text = "";
            Txt_Nome.Focus();
        }
    }
}
