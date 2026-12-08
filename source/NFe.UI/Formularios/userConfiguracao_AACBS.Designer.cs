using System.Drawing;
using System.Windows.Forms;
using MetroFramework.Controls;

namespace NFe.UI.Formularios
{
    partial class userConfiguracao_AACBS
    {
        #region Código gerado pelo Designer

        private void InitializeComponent()
        {
            this.chkHabilitado = new MetroCheckBox();
            this.lblCnpjMatriz = new MetroLabel();
            this.txtCnpjMatriz = new MetroTextBox();
            this.lblClientID = new MetroLabel();
            this.txtClientID = new MetroTextBox();
            this.lblClientSecret = new MetroLabel();
            this.txtClientSecret = new MetroTextBox();
            this.lblAmbiente = new MetroLabel();
            this.cbAmbiente = new MetroComboBox();
            this.lblAviso = new MetroLabel();
            this.SuspendLayout();

            this.chkHabilitado.AutoSize = true;
            this.chkHabilitado.Location = new Point(16, 18);
            this.chkHabilitado.Name = "chkHabilitado";
            this.chkHabilitado.TabIndex = 0;
            this.chkHabilitado.Text = "Habilitar integração AACBS";
            this.chkHabilitado.UseSelectable = true;
            this.chkHabilitado.CheckedChanged += this.Alterar;

            this.lblCnpjMatriz.AutoSize = true;
            this.lblCnpjMatriz.Location = new Point(16, 56);
            this.lblCnpjMatriz.Name = "lblCnpjMatriz";
            this.lblCnpjMatriz.Text = "CNPJ da matriz (14 dígitos)";

            this.txtCnpjMatriz.Location = new Point(16, 81);
            this.txtCnpjMatriz.Name = "txtCnpjMatriz";
            this.txtCnpjMatriz.Size = new Size(184, 29);
            this.txtCnpjMatriz.TabIndex = 1;
            this.txtCnpjMatriz.UseSelectable = true;
            this.txtCnpjMatriz.TextChanged += this.Alterar;

            this.lblAmbiente.AutoSize = true;
            this.lblAmbiente.Location = new Point(222, 56);
            this.lblAmbiente.Name = "lblAmbiente";
            this.lblAmbiente.Text = "Ambiente";

            this.cbAmbiente.FormattingEnabled = true;
            this.cbAmbiente.Items.Add("Produção Beta da Receita Federal");
            this.cbAmbiente.Location = new Point(222, 81);
            this.cbAmbiente.Name = "cbAmbiente";
            this.cbAmbiente.Size = new Size(284, 29);
            this.cbAmbiente.TabIndex = 2;
            this.cbAmbiente.UseSelectable = true;
            this.cbAmbiente.SelectedIndexChanged += this.Alterar;

            this.lblClientID.AutoSize = true;
            this.lblClientID.Location = new Point(16, 131);
            this.lblClientID.Name = "lblClientID";
            this.lblClientID.Text = "ClientID";

            this.txtClientID.Location = new Point(16, 156);
            this.txtClientID.Name = "txtClientID";
            this.txtClientID.Size = new Size(490, 29);
            this.txtClientID.TabIndex = 3;
            this.txtClientID.UseSelectable = true;
            this.txtClientID.TextChanged += this.Alterar;

            this.lblClientSecret.AutoSize = true;
            this.lblClientSecret.Location = new Point(16, 206);
            this.lblClientSecret.Name = "lblClientSecret";
            this.lblClientSecret.Text = "ClientSecret";

            this.txtClientSecret.Location = new Point(16, 231);
            this.txtClientSecret.Name = "txtClientSecret";
            this.txtClientSecret.Size = new Size(490, 29);
            this.txtClientSecret.TabIndex = 4;
            this.txtClientSecret.UseSelectable = true;
            this.txtClientSecret.UseSystemPasswordChar = true;
            this.txtClientSecret.TextChanged += this.Alterar;

            this.lblAviso.AutoSize = true;
            this.lblAviso.Location = new Point(16, 277);
            this.lblAviso.Name = "lblAviso";

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Controls.Add(this.chkHabilitado);
            this.Controls.Add(this.lblCnpjMatriz);
            this.Controls.Add(this.txtCnpjMatriz);
            this.Controls.Add(this.lblAmbiente);
            this.Controls.Add(this.cbAmbiente);
            this.Controls.Add(this.lblClientID);
            this.Controls.Add(this.txtClientID);
            this.Controls.Add(this.lblClientSecret);
            this.Controls.Add(this.txtClientSecret);
            this.Controls.Add(this.lblAviso);
            this.Name = "userConfiguracao_AACBS";
            this.Size = new Size(560, 325);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MetroCheckBox chkHabilitado;
        private MetroLabel lblCnpjMatriz;
        private MetroTextBox txtCnpjMatriz;
        private MetroLabel lblClientID;
        private MetroTextBox txtClientID;
        private MetroLabel lblClientSecret;
        private MetroTextBox txtClientSecret;
        private MetroLabel lblAmbiente;
        private MetroComboBox cbAmbiente;
        private MetroLabel lblAviso;

        #endregion
    }
}
