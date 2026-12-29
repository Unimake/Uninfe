using MetroFramework.Forms;
using NFe.Components;
using NFe.Settings;
using NFe.Threadings;
using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NFe.UI
{
    public partial class Form_Main : MetroForm
    {
        private bool first = false;
        private bool servicoInstaladoErodando = false;
        private readonly string srvName = Propriedade.ServiceName;
        private menu _menu;
        private bool _maximized;
        private bool _formloaded = false;
        private bool _encerramentoExecutado = false;

        public Form_Main()
        {
            InitializeComponent();

            uninfeDummy.mainForm = this;
            uninfeDummy.UltimoAcessoConfiguracao = DateTime.MinValue;

            SystemEvents.SessionEnding += SystemEvents_SessionEnding;
        }

        private void EnsureMenu()
        {
            if (_menu == null || _menu.IsDisposed || !Controls.Contains(_menu))
            {
                _menu?.Dispose();
                _menu = new menu();
                Controls.Add(_menu);
                _menu.Dock = DockStyle.Fill;
            }

            _menu.Visible = true;
            _menu.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var error = false;
            try
            {
                //
                //SERVICO: danasa 7/2011
                //servico está instalado e rodando?
                servicoInstaladoErodando = Propriedade.ServicoRodando;

                tbSeparator1.Visible =
                    tbRestartServico.Visible =
                    tbPararServico.Visible = servicoInstaladoErodando;

                ///
                /// danasa 9-2009
                ///
                MinimumSize = new Size(800, 630);
                MaximumSize = new Size(800, 630);
                //Trazer minimizado e no systray
                notifyIcon1.Text = NFe.Components.Propriedade.NomeAplicacao + " - " + NFe.Components.Propriedade.DescricaoAplicacao;
                notifyIcon1.Visible = true;
                WindowState = FormWindowState.Minimized;
                Visible = false;
                ShowInTaskbar = false;

                try
                {
                    ConfiguracaoApp.StartVersoes();
                }
                catch (Exception ex)
                {
                    Auxiliar.WriteLog("Falha ao carregar as configurações do UniNFe. " + ex.Message, true, true);
                }

                EnsureMenu();

                notifyIcon1.Icon = Icon = Properties.Resources.uninfe_icon;

                cmAbrir.Text = "Abrir " + Propriedade.NomeAplicacao;
                cmFechar.Text = "Fechar " + Propriedade.NomeAplicacao;
                cmSobre.Text = "Sobre o " + Propriedade.NomeAplicacao;
                cmManual.Text = "Manual do " + Propriedade.NomeAplicacao;
                cmManual.Enabled = File.Exists(Path.Combine(Propriedade.PastaExecutavel, Propriedade.NomeAplicacao + ".pdf"));

                if (!servicoInstaladoErodando)     //danasa 12/8/2011
                {
                    //Definir eventos de controles de execução das thread´s de serviços do UniNFe. Wandrey 26/07/2011
                    new ThreadControlEvents();  //danasa 12/8/2011
                }

                ThreadService.NotifyIconUniNFe = notifyIcon1;

                IniciarServicosMonitor();
                VerificaAtualizacaoAutomatica();
            }
            finally
            {
                if (!error)
                {
                    updateControleDoServico();
                }
            }
        }

        private void VerificaAtualizacaoAutomatica()
        {
            if (!ConfiguracaoApp.ManterAtualizado || ConfiguracaoApp.ExecutadoModoSilencioso)
            {
                return;
            }

            Task.Run(() =>
            {
                try
                {
                    IWebProxy proxy = null;

                    if (ConfiguracaoApp.Proxy)
                    {
                        proxy = Unimake.Net.Utility.GetProxy(ConfiguracaoApp.ProxyServidor,
                            ConfiguracaoApp.ProxyUsuario,
                            ConfiguracaoApp.ProxySenha,
                            ConfiguracaoApp.ProxyPorta,
                            ConfiguracaoApp.DetectarConfiguracaoProxyAuto);
                    }

                    using (var update = new UniNFeUpdate(proxy))
                    {
                        if (update.VerificaVersao())
                        {
                            AvisarAtualizacaoAutomatica("Existe uma atualização disponível. Acesse 'Atualizar o UniNFe' quando desejar instalar.", ToolTipIcon.Info);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Auxiliar.WriteLog("Falha ao verificar atualização automática do UniNFe. " + ex.Message, true, true);
                    AvisarAtualizacaoAutomatica("Não foi possível verificar atualizações. O Monitor continua funcionando.", ToolTipIcon.Warning);
                }
            });
        }

        private void IniciarServicosMonitor()
        {
            if (IsDisposed || Disposing || _encerramentoExecutado || Propriedade.EncerrarApp)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action(IniciarServicosMonitor));
                return;
            }

            //Executar os serviços do UniNFe em novas threads
            //Tem que ser carregado depois que o formulário da MainForm estiver totalmente carregado para evitar Erros.
            ExecutaServicos();
        }

        private void AvisarAtualizacaoAutomatica(string mensagem, ToolTipIcon icone)
        {
            if (IsDisposed || Disposing || _encerramentoExecutado || !IsHandleCreated)
            {
                return;
            }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => AvisarAtualizacaoAutomatica(mensagem, icone)));
                    return;
                }

                if (notifyIcon1.Visible)
                {
                    notifyIcon1.ShowBalloonTip(10000, "Atualização do UniNFe", mensagem, icone);
                }
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLog("Falha ao exibir aviso de atualização do UniNFe. " + ex.Message, true, true);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            if (first)
            {
                //Faz a aplicação sumir da barra de tarefas
                //danasa
                //  Se usuario mudar o tamanho da janela, não pode desaparece-la da taskbar
                if (WindowState == FormWindowState.Minimized)
                {
                    ShowInTaskbar = false;
                }
            }
            first = true;

            base.OnResize(e);
        }

        protected override void OnClosed(EventArgs e)
        {
            EncerrarAplicacao(false, "fechamento do aplicativo");
            SystemEvents.SessionEnding -= SystemEvents_SessionEnding;

            foreach (var uc in Controls)
            {
                if (uc is MetroFramework.Controls.MetroUserControl)
                {
                    (uc as MetroFramework.Controls.MetroUserControl).Dispose();
                }
            }
            base.OnClosed(e);
        }

        private void SystemEvents_SessionEnding(object sender, SessionEndingEventArgs e)
        {
            EncerrarAplicacao(false, "encerramento do Windows");
        }

        private void EncerrarAplicacao(bool fechaServico, string origem)
        {
            if (_encerramentoExecutado)
            {
                return;
            }

            _encerramentoExecutado = true;
            Propriedade.EncerrarApp = true;

            try
            {
                Auxiliar.WriteLog("Encerrando UniNFe por " + origem + ". Parando serviços e removendo arquivos .lock.", false, true);
                PararServicos(fechaServico);
                Empresas.ClearLockFiles(false);
            }
            catch (Exception ex)
            {
                Auxiliar.WriteLog("Falha ao encerrar UniNFe por " + origem + ": " + ex.Message, true, true);
            }

            notifyIcon1.Visible = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_formloaded)
            {
                SaveForm();
            }

            //
            // TODO: Aqui, deveriamos verificar se ainda existe alguma Thread pendente antes de fechar
            //
            if (e.CloseReason == CloseReason.UserClosing && !Propriedade.EncerrarApp)
            {
                // se o botão de fechar for pressionado pelo usuário, o mainform não será fechado em sim minimizado.
                e.Cancel = true;
                ///
                /// verifica se o processo de manutencao de empresas está ativo
                ///
                foreach (var uc in Controls)
                {
                    if (uc.GetType().Equals(typeof(userConfiguracoes)))
                    {
                        if (!((userConfiguracoes)uc).VerificaSeAbandona())
                        {
                            return;
                        }

                        break;
                    }
                }
                // hide this and metro owner
                Form form = this;
                do
                {
                    form.Hide();
                } while ((form = form.Owner) != null);

                notifyIcon1.Visible = true;
            }
            else
            {
                e.Cancel = false;  //se o PC for desligado o windows o fecha automaticamente.
            }
            base.OnFormClosing(e);
        }

        private void Form_Main_ControlRemoved(object sender, ControlEventArgs e)
        {
            if (e.Control != null && !Propriedade.EncerrarApp)
            {
                if (e.Control.GetType().Equals(typeof(userConfiguracoes)))
                {
                    RestartServicos();
                }
            }
        }

        #region Métodos gerais

        private void SaveForm()
        {
            uninfeDummy.xmlParams.SaveForm(this, "\\main");
            uninfeDummy.xmlParams.Save();
        }

        public void updateControleDoServico()
        {
            if (servicoInstaladoErodando)
            {
                tbPararServico.Enabled = ServiceProcess.StatusService(srvName) == System.ServiceProcess.ServiceControllerStatus.Running;
                tbRestartServico.Enabled = ServiceProcess.StatusService(srvName) == System.ServiceProcess.ServiceControllerStatus.Stopped;
            }
        }

        #region ExecutaServicos()

        /// <summary>
        /// Metodo responsável por iniciar os serviços do UniNFe em threads diferentes
        /// </summary>
        public void ExecutaServicos(bool updateOptions = true)
        {
            if (servicoInstaladoErodando)
            {
                ThreadService.RecarregarConfiguracaoDaTela();

                switch (ServiceProcess.StatusService(srvName))
                {
                    case System.ServiceProcess.ServiceControllerStatus.Stopped:
                        ServiceProcess.StartService(srvName, 40000);
                        break;

                    case System.ServiceProcess.ServiceControllerStatus.Paused:
                        ServiceProcess.RestartService(srvName, 40000);
                        break;
                }
                if (updateOptions)
                {
                    updateControleDoServico();
                }
            }
            else
            {
                ThreadService.Start();
            }
        }

        #endregion ExecutaServicos()

        #region PararServicos()

        public void PararServicos(bool fechaServico)
        {
            if (servicoInstaladoErodando)
            {
                if (fechaServico)
                {
                    ServiceProcess.StopService(srvName, 40000);
                }
            }
            else
            {
                ThreadService.Stop();
            }
        }

        #endregion PararServicos()

        public void PararServicosParaAtualizacao()
        {
            if (servicoInstaladoErodando)
            {
                ServiceProcess.StopService(srvName, 40000);
                if (ServiceProcess.StatusService(srvName) != System.ServiceProcess.ServiceControllerStatus.Stopped)
                {
                    throw new InvalidOperationException("Aguarde a conclusão da parada do serviço antes de instalar a atualização.");
                }
            }
            else
            {
                ThreadService.PararParaAtualizacao();
            }
        }

        public void RetomarServicosAposAtualizacao()
        {
            if (servicoInstaladoErodando)
            {
                using (var servico = new System.ServiceProcess.ServiceController(srvName))
                {
                    if (servico.Status == System.ServiceProcess.ServiceControllerStatus.StopPending)
                    {
                        servico.WaitForStatus(System.ServiceProcess.ServiceControllerStatus.Stopped);
                    }
                }
                ServiceProcess.StartService(srvName, 40000);
            }
            else
            {
                ThreadService.RetomarAposAtualizacao();
            }
        }

        #endregion Métodos gerais

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            EnsureMenu();
            if (!_formloaded)
            {
                _maximized = false;
                try
                {
                    if (uninfeDummy.xmlParams.ValueExists(Name, "WindowState"))
                    {
                        switch (uninfeDummy.xmlParams.ReadValue(Name + "\\main", "WindowState", 0))
                        {
                            case 2:
                                _maximized = true;
                                break;
                        }
                    }
                }
                catch { }
            }

            BringToFront();
            Show();

            //Voltar a janela em seu estado normal
            if (_maximized)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
                if (!_formloaded)
                {
                    try
                    {
                        uninfeDummy.xmlParams.LoadForm(this, "\\main", true);
                    }
                    catch { }
                }
            }
            // Faz a aplicação aparecer na barra de tarefas.
            ShowInTaskbar = true;
            _formloaded = true;
            _maximized = false;

            Activate();
        }

        private void cmAbrir_Click(object sender, EventArgs e) => notifyIcon1_MouseDoubleClick(sender, null);

        private void tbPararServico_Click(object sender, EventArgs e)
        {
            uninfeDummy.opServicos = uninfeOpcoes2.opStopServico;
            MetroTaskWindow.ShowTaskWindow(this, "", new NFe.UI.Formularios.UserControl2());
        }

        private void tbRestartServico_Click(object sender, EventArgs e)
        {
            uninfeDummy.opServicos = uninfeOpcoes2.opRestartServico;
            MetroTaskWindow.ShowTaskWindow(this, "", new NFe.UI.Formularios.UserControl2());
        }

        private bool MainVisible => WindowState != FormWindowState.Minimized && Visible;

        private void cmConfiguracoes_Click(object sender, EventArgs e)
        {
            if (!MainVisible)
            {
                if (!string.IsNullOrEmpty(ConfiguracaoApp.SenhaConfig) && uninfeDummy.TempoExpirou())
                {
                    if (!FormSenha.SolicitaSenha(false))
                    {
                        return;
                    }

                    uninfeDummy.UltimoAcessoConfiguracao = DateTime.Now;
                }
                FormDummy.ShowModulo(uninfeOpcoes.opConfiguracoes);
            }
            else
            {
                _menu.Show(uninfeOpcoes.opConfiguracoes);
            }
        }

        private void cmSituacaoServicos_Click(object sender, EventArgs e)
        {
            if (!MainVisible)
            {
                FormDummy.ShowModulo(uninfeOpcoes.opServicos);
            }
            else
            {
                _menu.Show(uninfeOpcoes.opServicos);
            }
        }

        private void cmConsultaCadastro_Click(object sender, EventArgs e)
        {
            if (!MainVisible)
            {
                FormDummy.ShowModulo(uninfeOpcoes.opCadastro);
            }
            else
            {
                _menu.Show(uninfeOpcoes.opCadastro);
            }
        }

        private void cmDANFE_Click(object sender, EventArgs e)
        {
            if (MainVisible)
            {
                _menu.Show(uninfeOpcoes.opDanfe);
            }
        }

        private void cmLogs_Click(object sender, EventArgs e)
        {
            if (!MainVisible)
            {
                FormDummy.ShowModulo(uninfeOpcoes.opLogs);
            }
            else
            {
                _menu.Show(uninfeOpcoes.opLogs);
            }
        }

        private void cmMunicipios_Click(object sender, EventArgs e)
        {
            if (!MainVisible)
            {
                FormDummy.ShowModulo(uninfeOpcoes.opMunicipios);
            }
            else
            {
                _menu.Show(uninfeOpcoes.opMunicipios);
            }
        }

        private void cmValidarXML_Click(object sender, EventArgs e)
        {
            if (!MainVisible)
            {
                FormDummy.ShowModulo(uninfeOpcoes.opValidarXML);
            }
            else
            {
                _menu.Show(uninfeOpcoes.opValidarXML);
            }
        }

        private void cmManual_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(Propriedade.UrlManualUniNFe);
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(uninfeDummy.mainForm, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmSobre_Click(object sender, EventArgs e)
        {
            if (!MainVisible)
            {
                FormDummy.ShowModulo(uninfeOpcoes.opSobre);
            }
            else
            {
                _menu.Show(uninfeOpcoes.opSobre);
            }
        }

        private void cmFechar_Click(object sender, EventArgs e)
        {
            if (ConfiguracaoApp.ConfirmaSaida)
            {
                if (MetroFramework.MetroMessageBox.Show(this,
                            "Confirma o encerramento do " + NFe.Components.Propriedade.NomeAplicacao + "?",
                            "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {
                    Propriedade.EncerrarApp = true;
                    notifyIcon1.Visible = false;
                    Close();
                }
            }
            else
            {
                Propriedade.EncerrarApp = true;
                notifyIcon1.Visible = false;
                Close();
            }
        }

        public void updateVisual()
        {
            var Components = Controls.Cast<object>()
                .Where(obj => !ReferenceEquals(obj, _menu))
                .OfType<MetroFramework.Controls.MetroUserControl>();
            foreach (var c in Components)
            {
                uninfeDummy.ClearControls(c, false, false);
                ((UserControl1)c).UpdateControles();
            }

            if (_menu != null)
            {
                _menu.UpdateControles();
            }
            Refresh();
        }

        public void _RestartServicos()
        {
            PararServicos(true);
            ExecutaServicos();
        }

        public void RestartServicos()
        {
            if (Empresas.Configuracoes.Count == 0)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    "É necessário cadastrar e configurar a(s) empresa(s) que será(ão) gerenciada(s) pelo aplicativo.", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            uninfeDummy.opServicos = uninfeOpcoes2.opRestartTasks;
            MetroTaskWindow.ShowTaskWindow(this, "", new NFe.UI.Formularios.UserControl2());
        }

        private void metroContextMenu1_Opening(object sender, CancelEventArgs e)
        {
            cmValidarXML.Enabled = (NFe.Settings.Empresas.Configuracoes.Count > 0);

            cmSituacaoServicos.Visible =
            cmConsultaCadastro.Visible = (NFe.Settings.Empresas.CountEmpresasNFe > 0);

            cmMunicipios.Visible = Empresas.CountEmpresasNFse > 0;
        }
    }
}
