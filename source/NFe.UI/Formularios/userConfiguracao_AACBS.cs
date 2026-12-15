using System;
using System.ComponentModel;
using MetroFramework.Controls;
using NFe.Settings;
using Unimake.Business.DFe.Servicos;

namespace NFe.UI.Formularios
{
    [ToolboxItem(false)]
    public partial class userConfiguracao_AACBS : MetroUserControl
    {
        private bool carregandoDados;
        private bool segredoInvalido;
        private int ambienteCarregado;

        public event EventHandler changeEvent;

        public userConfiguracao_AACBS()
        {
            InitializeComponent();
            cbAmbiente.Items.Clear();
            cbAmbiente.Items.AddRange(new object[] { "Produção", "Produção Restrita (Piloto)" });
        }

        public void Populate(Empresa empresa)
        {
            carregandoDados = true;
            try
            {
                segredoInvalido = empresa.AACBSClientSecretInvalido;
                ambienteCarregado = empresa.AACBSAmbiente;
                chkHabilitado.Checked = empresa.AACBSHabilitado;
                txtCnpjMatriz.Text = empresa.AACBSCnpjMatriz ?? string.Empty;
                txtClientID.Text = empresa.AACBSClientID ?? string.Empty;
                txtClientSecret.Text = empresa.AACBSClientSecret ?? string.Empty;
                switch (ambienteCarregado)
                {
                    case (int)TipoAmbiente.Producao:
                        cbAmbiente.SelectedIndex = 0;
                        break;
                    case (int)TipoAmbiente.Homologacao:
                        cbAmbiente.SelectedIndex = 1;
                        break;
                    default:
                        cbAmbiente.SelectedIndex = -1;
                        break;
                }
                AtualizarControles();
            }
            finally
            {
                carregandoDados = false;
            }
        }

        public bool TemAlteracoes(Empresa empresa)
        {
            return ObterRascunho(empresa).ConfiguracaoAACBSDiferente(empresa);
        }

        public void Validar(Empresa empresa)
        {
            var rascunho = ObterRascunho(empresa);
            if (!rascunho.ConfiguracaoAACBSDiferente(empresa))
            {
                return;
            }

            if (rascunho.AACBSHabilitado)
            {
                var erro = rascunho.ObterErroConfiguracaoAACBS();
                if (erro != null)
                {
                    throw new InvalidOperationException(erro);
                }
            }

            rascunho.CopiarConfiguracaoAACBSPara(empresa);
        }

        private Empresa ObterRascunho(Empresa empresa)
        {
            var habilitado = chkHabilitado.Checked;
            var segredo = habilitado ? txtClientSecret.Text : empresa.AACBSClientSecret;
            return new Empresa
            {
                AACBSHabilitado = habilitado,
                AACBSCnpjMatriz = habilitado ? txtCnpjMatriz.Text.Trim() : empresa.AACBSCnpjMatriz,
                AACBSClientID = habilitado ? txtClientID.Text : empresa.AACBSClientID,
                AACBSClientSecret = segredo,
                AACBSClientSecretProtegido = string.IsNullOrEmpty(segredo) ? empresa.AACBSClientSecretProtegido : null,
                AACBSAmbiente = habilitado ? ObterAmbienteSelecionado() : empresa.AACBSAmbiente
            };
        }

        private int ObterAmbienteSelecionado()
        {
            switch (cbAmbiente.SelectedIndex)
            {
                case 0: return (int)TipoAmbiente.Producao;
                case 1: return (int)TipoAmbiente.Homologacao;
                default:
                    return Empresa.TentarObterAmbienteAACBS(ambienteCarregado, out _) ? 0 : ambienteCarregado;
            }
        }

        private void Alterar(object sender, EventArgs e)
        {
            if (carregandoDados)
            {
                return;
            }

            AtualizarControles();
            changeEvent?.Invoke(sender, e);
        }

        private void AtualizarControles()
        {
            txtCnpjMatriz.Enabled = txtClientID.Enabled = txtClientSecret.Enabled = cbAmbiente.Enabled = chkHabilitado.Checked;
            lblAviso.Text = segredoInvalido && string.IsNullOrEmpty(txtClientSecret.Text)
                ? "O ClientSecret protegido não pôde ser lido. Informe o segredo novamente."
                : chkHabilitado.Checked && cbAmbiente.SelectedIndex < 0
                    ? "Selecione Produção ou Produção Restrita (Piloto)."
                    : string.Empty;
        }

        public void FocusFirstControl()
        {
            chkHabilitado.Focus();
        }
    }
}
