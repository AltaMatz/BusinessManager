namespace BusinessManager
{
    partial class BusinessManager
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            titleLabel = new Label();
            creaAziendaLabel = new Label();
            nomeAziendaTextBox = new TextBox();
            nomeAziendaLabel = new Label();
            nomeDirettoreLabel = new Label();
            nomeDirettoreTextBox = new TextBox();
            cognomeDirettoreLabel = new Label();
            cognomeDirettoreTextBox = new TextBox();
            viaLabel = new Label();
            viaTextBox = new TextBox();
            civicoLabel = new Label();
            civicoTextBox = new TextBox();
            paeseLabel = new Label();
            paeseTextBox = new TextBox();
            capLabel = new Label();
            capTextBox = new TextBox();
            dragAndDropLogoLabel = new Label();
            confermaCreazioneButton = new Button();
            openLogoDialog = new OpenFileDialog();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Font = new Font("Stencil", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(24, 24);
            titleLabel.Margin = new Padding(15, 15, 0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(806, 95);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Business Manager";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // creaAziendaLabel
            // 
            creaAziendaLabel.AutoSize = true;
            creaAziendaLabel.Font = new Font("Stencil", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            creaAziendaLabel.ForeColor = Color.Lime;
            creaAziendaLabel.Location = new Point(24, 172);
            creaAziendaLabel.Margin = new Padding(15, 0, 0, 0);
            creaAziendaLabel.Name = "creaAziendaLabel";
            creaAziendaLabel.Size = new Size(430, 47);
            creaAziendaLabel.TabIndex = 1;
            creaAziendaLabel.Text = "CREA NUOVA AZIENDA";
            // 
            // nomeAziendaTextBox
            // 
            nomeAziendaTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeAziendaTextBox.Location = new Point(24, 284);
            nomeAziendaTextBox.Margin = new Padding(20, 10, 20, 10);
            nomeAziendaTextBox.MaxLength = 30;
            nomeAziendaTextBox.Name = "nomeAziendaTextBox";
            nomeAziendaTextBox.Size = new Size(350, 47);
            nomeAziendaTextBox.TabIndex = 2;
            // 
            // nomeAziendaLabel
            // 
            nomeAziendaLabel.AutoSize = true;
            nomeAziendaLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeAziendaLabel.ForeColor = Color.FromArgb(0, 192, 0);
            nomeAziendaLabel.Location = new Point(24, 239);
            nomeAziendaLabel.Margin = new Padding(15, 20, 0, 0);
            nomeAziendaLabel.Name = "nomeAziendaLabel";
            nomeAziendaLabel.Size = new Size(226, 35);
            nomeAziendaLabel.TabIndex = 3;
            nomeAziendaLabel.Text = "Nome Azienda";
            // 
            // nomeDirettoreLabel
            // 
            nomeDirettoreLabel.AutoSize = true;
            nomeDirettoreLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeDirettoreLabel.ForeColor = Color.FromArgb(0, 192, 0);
            nomeDirettoreLabel.Location = new Point(24, 351);
            nomeDirettoreLabel.Margin = new Padding(15, 10, 0, 0);
            nomeDirettoreLabel.Name = "nomeDirettoreLabel";
            nomeDirettoreLabel.Size = new Size(267, 35);
            nomeDirettoreLabel.TabIndex = 5;
            nomeDirettoreLabel.Text = "Nome Direttore";
            // 
            // nomeDirettoreTextBox
            // 
            nomeDirettoreTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeDirettoreTextBox.Location = new Point(24, 396);
            nomeDirettoreTextBox.Margin = new Padding(20, 10, 20, 10);
            nomeDirettoreTextBox.MaxLength = 20;
            nomeDirettoreTextBox.Name = "nomeDirettoreTextBox";
            nomeDirettoreTextBox.Size = new Size(350, 47);
            nomeDirettoreTextBox.TabIndex = 6;
            // 
            // cognomeDirettoreLabel
            // 
            cognomeDirettoreLabel.AutoSize = true;
            cognomeDirettoreLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cognomeDirettoreLabel.ForeColor = Color.FromArgb(0, 192, 0);
            cognomeDirettoreLabel.Location = new Point(414, 351);
            cognomeDirettoreLabel.Margin = new Padding(15, 10, 0, 0);
            cognomeDirettoreLabel.Name = "cognomeDirettoreLabel";
            cognomeDirettoreLabel.Size = new Size(323, 35);
            cognomeDirettoreLabel.TabIndex = 9;
            cognomeDirettoreLabel.Text = "Cognome Direttore";
            // 
            // cognomeDirettoreTextBox
            // 
            cognomeDirettoreTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cognomeDirettoreTextBox.Location = new Point(414, 396);
            cognomeDirettoreTextBox.Margin = new Padding(20, 10, 20, 10);
            cognomeDirettoreTextBox.MaxLength = 20;
            cognomeDirettoreTextBox.Name = "cognomeDirettoreTextBox";
            cognomeDirettoreTextBox.Size = new Size(350, 47);
            cognomeDirettoreTextBox.TabIndex = 8;
            // 
            // viaLabel
            // 
            viaLabel.AutoSize = true;
            viaLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            viaLabel.ForeColor = Color.FromArgb(0, 192, 0);
            viaLabel.Location = new Point(24, 463);
            viaLabel.Margin = new Padding(15, 10, 0, 0);
            viaLabel.Name = "viaLabel";
            viaLabel.Size = new Size(64, 35);
            viaLabel.TabIndex = 10;
            viaLabel.Text = "Via";
            // 
            // viaTextBox
            // 
            viaTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            viaTextBox.Location = new Point(24, 508);
            viaTextBox.Margin = new Padding(20, 10, 20, 10);
            viaTextBox.MaxLength = 30;
            viaTextBox.Name = "viaTextBox";
            viaTextBox.Size = new Size(350, 47);
            viaTextBox.TabIndex = 11;
            // 
            // civicoLabel
            // 
            civicoLabel.AutoSize = true;
            civicoLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            civicoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            civicoLabel.Location = new Point(414, 463);
            civicoLabel.Margin = new Padding(15, 10, 0, 0);
            civicoLabel.Name = "civicoLabel";
            civicoLabel.Size = new Size(45, 35);
            civicoLabel.TabIndex = 12;
            civicoLabel.Text = "N.";
            // 
            // civicoTextBox
            // 
            civicoTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            civicoTextBox.Location = new Point(414, 508);
            civicoTextBox.Margin = new Padding(20, 10, 20, 10);
            civicoTextBox.MaxLength = 3;
            civicoTextBox.Name = "civicoTextBox";
            civicoTextBox.Size = new Size(50, 47);
            civicoTextBox.TabIndex = 13;
            // 
            // paeseLabel
            // 
            paeseLabel.AutoSize = true;
            paeseLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paeseLabel.ForeColor = Color.FromArgb(0, 192, 0);
            paeseLabel.Location = new Point(24, 575);
            paeseLabel.Margin = new Padding(15, 10, 0, 0);
            paeseLabel.Name = "paeseLabel";
            paeseLabel.Size = new Size(106, 35);
            paeseLabel.TabIndex = 14;
            paeseLabel.Text = "Paese";
            // 
            // paeseTextBox
            // 
            paeseTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paeseTextBox.Location = new Point(24, 620);
            paeseTextBox.Margin = new Padding(20, 10, 20, 10);
            paeseTextBox.MaxLength = 30;
            paeseTextBox.Name = "paeseTextBox";
            paeseTextBox.Size = new Size(350, 47);
            paeseTextBox.TabIndex = 15;
            // 
            // capLabel
            // 
            capLabel.AutoSize = true;
            capLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            capLabel.ForeColor = Color.FromArgb(0, 192, 0);
            capLabel.Location = new Point(414, 575);
            capLabel.Margin = new Padding(15, 10, 0, 0);
            capLabel.Name = "capLabel";
            capLabel.Size = new Size(71, 35);
            capLabel.TabIndex = 16;
            capLabel.Text = "CAP";
            // 
            // capTextBox
            // 
            capTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            capTextBox.Location = new Point(414, 620);
            capTextBox.Margin = new Padding(20, 10, 20, 10);
            capTextBox.MaxLength = 5;
            capTextBox.Name = "capTextBox";
            capTextBox.Size = new Size(100, 47);
            capTextBox.TabIndex = 17;
            // 
            // dragAndDropLogoLabel
            // 
            dragAndDropLogoLabel.BorderStyle = BorderStyle.Fixed3D;
            dragAndDropLogoLabel.Cursor = Cursors.Hand;
            dragAndDropLogoLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dragAndDropLogoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            dragAndDropLogoLabel.Location = new Point(24, 687);
            dragAndDropLogoLabel.Margin = new Padding(15, 10, 0, 10);
            dragAndDropLogoLabel.Name = "dragAndDropLogoLabel";
            dragAndDropLogoLabel.Size = new Size(740, 200);
            dragAndDropLogoLabel.TabIndex = 18;
            dragAndDropLogoLabel.Text = "Trascina qui\r\nil tuo logo";
            dragAndDropLogoLabel.TextAlign = ContentAlignment.MiddleCenter;
            dragAndDropLogoLabel.Click += dragAndDropLogoLabel_Click;
            dragAndDropLogoLabel.DragDrop += dragAndDropLogoLabel_DragDrop;
            dragAndDropLogoLabel.DragEnter += dragAndDropLogoLabel_DragEnter;
            // 
            // confermaCreazioneButton
            // 
            confermaCreazioneButton.BackColor = Color.Black;
            confermaCreazioneButton.Cursor = Cursors.Hand;
            confermaCreazioneButton.Font = new Font("Stencil", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            confermaCreazioneButton.ForeColor = Color.Lime;
            confermaCreazioneButton.Location = new Point(24, 907);
            confermaCreazioneButton.Margin = new Padding(15, 10, 0, 15);
            confermaCreazioneButton.Name = "confermaCreazioneButton";
            confermaCreazioneButton.Size = new Size(740, 81);
            confermaCreazioneButton.TabIndex = 19;
            confermaCreazioneButton.Text = "CONFERMA CREAZIONE";
            confermaCreazioneButton.UseVisualStyleBackColor = false;
            confermaCreazioneButton.Click += confermaCreazioneButton_Click;
            // 
            // openLogoDialog
            // 
            openLogoDialog.FileName = "openLogoDialog";
            openLogoDialog.Title = "Inserisci il file immagine relativo al tuo logo";
            // 
            // BusinessManager
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1902, 1033);
            Controls.Add(confermaCreazioneButton);
            Controls.Add(dragAndDropLogoLabel);
            Controls.Add(capTextBox);
            Controls.Add(capLabel);
            Controls.Add(paeseTextBox);
            Controls.Add(paeseLabel);
            Controls.Add(civicoTextBox);
            Controls.Add(civicoLabel);
            Controls.Add(viaTextBox);
            Controls.Add(viaLabel);
            Controls.Add(cognomeDirettoreLabel);
            Controls.Add(cognomeDirettoreTextBox);
            Controls.Add(nomeDirettoreTextBox);
            Controls.Add(nomeDirettoreLabel);
            Controls.Add(nomeAziendaLabel);
            Controls.Add(nomeAziendaTextBox);
            Controls.Add(creaAziendaLabel);
            Controls.Add(titleLabel);
            Name = "BusinessManager";
            Text = "BM - Business Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label creaAziendaLabel;
        private TextBox nomeAziendaTextBox;
        private Label nomeAziendaLabel;
        private Label nomeDirettoreLabel;
        private TextBox nomeDirettoreTextBox;
        private Label cognomeDirettoreLabel;
        private TextBox cognomeDirettoreTextBox;
        private Label viaLabel;
        private TextBox viaTextBox;
        private Label civicoLabel;
        private TextBox civicoTextBox;
        private Label paeseLabel;
        private TextBox paeseTextBox;
        private Label capLabel;
        private TextBox capTextBox;
        private Label dragAndDropLogoLabel;
        private Button confermaCreazioneButton;
        private OpenFileDialog openLogoDialog;
    }
}
