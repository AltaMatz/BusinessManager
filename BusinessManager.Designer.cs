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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BusinessManager));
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
            creaAziendaPanel = new Panel();
            creaAziendaButton = new Button();
            creaClienteButton = new Button();
            creaPreventivoButton = new Button();
            creaClientePanel = new Panel();
            creaClienteLabel = new Label();
            nomeClienteLabel = new Label();
            nomeClienteTextBox = new TextBox();
            cognomeClienteLabel = new Label();
            cognomeClienteTextBox = new TextBox();
            aziendaAssociataLabel = new Label();
            aziendaAssociataClienteComboBox = new ComboBox();
            dragAndDropFirmaLabel = new Label();
            creaPreventivoPanel = new Panel();
            descrizionePreventivoTextBox = new TextBox();
            descrizionePreventivoLabel = new Label();
            clienteAssociatoPreventivoComboBox = new ComboBox();
            clienteAssociatoLabel = new Label();
            prezzoPreventivoTextBox = new NumericUpDown();
            creaPreventivoLabel = new Label();
            prezzoPreventivoLabel = new Label();
            aziendeFlowLayoutPanel = new FlowLayoutPanel();
            clientiFlowLayoutPanel = new FlowLayoutPanel();
            preventiviFlowLayoutPanel = new FlowLayoutPanel();
            elencoAziendeLabel = new Label();
            elencoClientiLabel = new Label();
            dettagliAziendaLabel = new Label();
            elencoPreventiviLabel = new Label();
            dettagliAziendaPanel = new Panel();
            annullaModificheAziendaButton = new Button();
            salvaModificheAziendaButton = new Button();
            deleteAziendaButton = new Button();
            editAziendaButton = new Button();
            dettaglioCapTextBox = new TextBox();
            dettaglioCapLabel = new Label();
            dettaglioPaeseTextBox = new TextBox();
            dettaglioPaeseLabel = new Label();
            dettaglioCivicoTextBox = new TextBox();
            dettaglioCivicoLabel = new Label();
            dettaglioViaTextBox = new TextBox();
            dettaglioViaLabel = new Label();
            dettaglioCDirettoreTextBox = new TextBox();
            dettaglioNDirettoreTextBox = new TextBox();
            dettaglioAziendaTextBox = new TextBox();
            dettaglioDirettoreLabel = new Label();
            dettaglioLogoPictureBox = new PictureBox();
            firmaLabel = new Label();
            firmaPictureBox = new PictureBox();
            separatoreDestroPanel = new Panel();
            separatoreSinistroPanel = new Panel();
            creaAziendaPanel.SuspendLayout();
            creaClientePanel.SuspendLayout();
            creaPreventivoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)prezzoPreventivoTextBox).BeginInit();
            dettagliAziendaPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dettaglioLogoPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)firmaPictureBox).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            creaAziendaLabel.Location = new Point(21, 20);
            creaAziendaLabel.Margin = new Padding(20, 20, 0, 20);
            creaAziendaLabel.Name = "creaAziendaLabel";
            creaAziendaLabel.Size = new Size(611, 47);
            creaAziendaLabel.TabIndex = 1;
            creaAziendaLabel.Text = "INFORMAZIONI NUOVA AZIENDA";
            // 
            // nomeAziendaTextBox
            // 
            nomeAziendaTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeAziendaTextBox.Location = new Point(20, 152);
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
            nomeAziendaLabel.Location = new Point(21, 107);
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
            nomeDirettoreLabel.Location = new Point(20, 219);
            nomeDirettoreLabel.Margin = new Padding(15, 10, 0, 0);
            nomeDirettoreLabel.Name = "nomeDirettoreLabel";
            nomeDirettoreLabel.Size = new Size(267, 35);
            nomeDirettoreLabel.TabIndex = 5;
            nomeDirettoreLabel.Text = "Nome Direttore";
            // 
            // nomeDirettoreTextBox
            // 
            nomeDirettoreTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeDirettoreTextBox.Location = new Point(20, 264);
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
            cognomeDirettoreLabel.Location = new Point(414, 219);
            cognomeDirettoreLabel.Margin = new Padding(15, 10, 0, 0);
            cognomeDirettoreLabel.Name = "cognomeDirettoreLabel";
            cognomeDirettoreLabel.Size = new Size(323, 35);
            cognomeDirettoreLabel.TabIndex = 9;
            cognomeDirettoreLabel.Text = "Cognome Direttore";
            // 
            // cognomeDirettoreTextBox
            // 
            cognomeDirettoreTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cognomeDirettoreTextBox.Location = new Point(414, 264);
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
            viaLabel.Location = new Point(20, 331);
            viaLabel.Margin = new Padding(15, 10, 0, 0);
            viaLabel.Name = "viaLabel";
            viaLabel.Size = new Size(64, 35);
            viaLabel.TabIndex = 10;
            viaLabel.Text = "Via";
            // 
            // viaTextBox
            // 
            viaTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            viaTextBox.Location = new Point(20, 376);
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
            civicoLabel.Location = new Point(414, 331);
            civicoLabel.Margin = new Padding(15, 10, 0, 0);
            civicoLabel.Name = "civicoLabel";
            civicoLabel.Size = new Size(45, 35);
            civicoLabel.TabIndex = 12;
            civicoLabel.Text = "N.";
            // 
            // civicoTextBox
            // 
            civicoTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            civicoTextBox.Location = new Point(414, 376);
            civicoTextBox.Margin = new Padding(20, 10, 20, 10);
            civicoTextBox.MaxLength = 5;
            civicoTextBox.Name = "civicoTextBox";
            civicoTextBox.Size = new Size(100, 47);
            civicoTextBox.TabIndex = 13;
            // 
            // paeseLabel
            // 
            paeseLabel.AutoSize = true;
            paeseLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paeseLabel.ForeColor = Color.FromArgb(0, 192, 0);
            paeseLabel.Location = new Point(20, 443);
            paeseLabel.Margin = new Padding(15, 10, 0, 0);
            paeseLabel.Name = "paeseLabel";
            paeseLabel.Size = new Size(106, 35);
            paeseLabel.TabIndex = 14;
            paeseLabel.Text = "Paese";
            // 
            // paeseTextBox
            // 
            paeseTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paeseTextBox.Location = new Point(20, 488);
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
            capLabel.Location = new Point(414, 443);
            capLabel.Margin = new Padding(15, 10, 0, 0);
            capLabel.Name = "capLabel";
            capLabel.Size = new Size(71, 35);
            capLabel.TabIndex = 16;
            capLabel.Text = "CAP";
            // 
            // capTextBox
            // 
            capTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            capTextBox.Location = new Point(414, 487);
            capTextBox.Margin = new Padding(20, 10, 20, 10);
            capTextBox.MaxLength = 5;
            capTextBox.Name = "capTextBox";
            capTextBox.Size = new Size(100, 47);
            capTextBox.TabIndex = 17;
            // 
            // dragAndDropLogoLabel
            // 
            dragAndDropLogoLabel.AllowDrop = true;
            dragAndDropLogoLabel.BorderStyle = BorderStyle.Fixed3D;
            dragAndDropLogoLabel.Cursor = Cursors.No;
            dragAndDropLogoLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dragAndDropLogoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            dragAndDropLogoLabel.Location = new Point(21, 554);
            dragAndDropLogoLabel.Margin = new Padding(15, 10, 0, 10);
            dragAndDropLogoLabel.Name = "dragAndDropLogoLabel";
            dragAndDropLogoLabel.Size = new Size(740, 229);
            dragAndDropLogoLabel.TabIndex = 18;
            dragAndDropLogoLabel.Text = "Trascina qui\r\nil tuo logo";
            dragAndDropLogoLabel.TextAlign = ContentAlignment.MiddleCenter;
            dragAndDropLogoLabel.DragDrop += dragAndDropLogoLabel_DragDrop;
            dragAndDropLogoLabel.DragEnter += dragAndDropLogoLabel_DragEnter;
            // 
            // confermaCreazioneButton
            // 
            confermaCreazioneButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            confermaCreazioneButton.BackColor = Color.Black;
            confermaCreazioneButton.Cursor = Cursors.Hand;
            confermaCreazioneButton.Font = new Font("Stencil", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            confermaCreazioneButton.ForeColor = Color.Lime;
            confermaCreazioneButton.Location = new Point(45, 925);
            confermaCreazioneButton.Margin = new Padding(15, 10, 0, 15);
            confermaCreazioneButton.Name = "confermaCreazioneButton";
            confermaCreazioneButton.Size = new Size(740, 81);
            confermaCreazioneButton.TabIndex = 19;
            confermaCreazioneButton.Text = "CONFERMA CREAZIONE";
            confermaCreazioneButton.UseVisualStyleBackColor = false;
            confermaCreazioneButton.Click += confermaCreazioneButton_Click;
            // 
            // creaAziendaPanel
            // 
            creaAziendaPanel.Controls.Add(creaAziendaLabel);
            creaAziendaPanel.Controls.Add(nomeAziendaLabel);
            creaAziendaPanel.Controls.Add(nomeAziendaTextBox);
            creaAziendaPanel.Controls.Add(nomeDirettoreLabel);
            creaAziendaPanel.Controls.Add(nomeDirettoreTextBox);
            creaAziendaPanel.Controls.Add(cognomeDirettoreLabel);
            creaAziendaPanel.Controls.Add(cognomeDirettoreTextBox);
            creaAziendaPanel.Controls.Add(viaLabel);
            creaAziendaPanel.Controls.Add(viaTextBox);
            creaAziendaPanel.Controls.Add(civicoLabel);
            creaAziendaPanel.Controls.Add(civicoTextBox);
            creaAziendaPanel.Controls.Add(paeseLabel);
            creaAziendaPanel.Controls.Add(paeseTextBox);
            creaAziendaPanel.Controls.Add(capLabel);
            creaAziendaPanel.Controls.Add(capTextBox);
            creaAziendaPanel.Controls.Add(dragAndDropLogoLabel);
            creaAziendaPanel.Location = new Point(24, 122);
            creaAziendaPanel.Name = "creaAziendaPanel";
            creaAziendaPanel.Size = new Size(806, 807);
            creaAziendaPanel.TabIndex = 20;
            // 
            // creaAziendaButton
            // 
            creaAziendaButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            creaAziendaButton.Cursor = Cursors.Hand;
            creaAziendaButton.Font = new Font("Stencil", 12F);
            creaAziendaButton.Location = new Point(1696, 49);
            creaAziendaButton.Margin = new Padding(5, 40, 15, 15);
            creaAziendaButton.Name = "creaAziendaButton";
            creaAziendaButton.Size = new Size(182, 40);
            creaAziendaButton.TabIndex = 21;
            creaAziendaButton.Text = "+ AZIENDA";
            creaAziendaButton.UseVisualStyleBackColor = true;
            creaAziendaButton.Click += creaAziendaButton_Click;
            // 
            // creaClienteButton
            // 
            creaClienteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            creaClienteButton.Cursor = Cursors.Hand;
            creaClienteButton.Font = new Font("Stencil", 12F);
            creaClienteButton.Location = new Point(1504, 49);
            creaClienteButton.Margin = new Padding(5, 40, 5, 15);
            creaClienteButton.Name = "creaClienteButton";
            creaClienteButton.Size = new Size(182, 40);
            creaClienteButton.TabIndex = 22;
            creaClienteButton.Text = "+ CLIENTE";
            creaClienteButton.UseVisualStyleBackColor = true;
            creaClienteButton.Click += creaClienteButton_Click;
            // 
            // creaPreventivoButton
            // 
            creaPreventivoButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            creaPreventivoButton.Cursor = Cursors.Hand;
            creaPreventivoButton.Font = new Font("Stencil", 12F);
            creaPreventivoButton.Location = new Point(1312, 49);
            creaPreventivoButton.Margin = new Padding(5, 40, 5, 15);
            creaPreventivoButton.Name = "creaPreventivoButton";
            creaPreventivoButton.Size = new Size(182, 40);
            creaPreventivoButton.TabIndex = 23;
            creaPreventivoButton.Text = "+ PREVENTIVO";
            creaPreventivoButton.UseVisualStyleBackColor = true;
            creaPreventivoButton.Click += creaPreventivoButton_Click;
            // 
            // creaClientePanel
            // 
            creaClientePanel.Controls.Add(creaClienteLabel);
            creaClientePanel.Controls.Add(nomeClienteLabel);
            creaClientePanel.Controls.Add(nomeClienteTextBox);
            creaClientePanel.Controls.Add(cognomeClienteLabel);
            creaClientePanel.Controls.Add(cognomeClienteTextBox);
            creaClientePanel.Controls.Add(aziendaAssociataLabel);
            creaClientePanel.Controls.Add(aziendaAssociataClienteComboBox);
            creaClientePanel.Controls.Add(dragAndDropFirmaLabel);
            creaClientePanel.Location = new Point(24, 122);
            creaClientePanel.Name = "creaClientePanel";
            creaClientePanel.Size = new Size(806, 807);
            creaClientePanel.TabIndex = 24;
            creaClientePanel.Visible = false;
            // 
            // creaClienteLabel
            // 
            creaClienteLabel.AutoSize = true;
            creaClienteLabel.Font = new Font("Stencil", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            creaClienteLabel.ForeColor = Color.Lime;
            creaClienteLabel.Location = new Point(20, 20);
            creaClienteLabel.Margin = new Padding(20, 20, 0, 20);
            creaClienteLabel.Name = "creaClienteLabel";
            creaClienteLabel.Size = new Size(605, 47);
            creaClienteLabel.TabIndex = 2;
            creaClienteLabel.Text = "INFORMAZIONI NUOVO CLIENTE";
            // 
            // nomeClienteLabel
            // 
            nomeClienteLabel.AutoSize = true;
            nomeClienteLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeClienteLabel.ForeColor = Color.FromArgb(0, 192, 0);
            nomeClienteLabel.Location = new Point(21, 107);
            nomeClienteLabel.Margin = new Padding(15, 20, 0, 0);
            nomeClienteLabel.Name = "nomeClienteLabel";
            nomeClienteLabel.Size = new Size(223, 35);
            nomeClienteLabel.TabIndex = 4;
            nomeClienteLabel.Text = "Nome Cliente";
            // 
            // nomeClienteTextBox
            // 
            nomeClienteTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomeClienteTextBox.Location = new Point(21, 152);
            nomeClienteTextBox.Margin = new Padding(20, 10, 20, 10);
            nomeClienteTextBox.MaxLength = 30;
            nomeClienteTextBox.Name = "nomeClienteTextBox";
            nomeClienteTextBox.Size = new Size(350, 47);
            nomeClienteTextBox.TabIndex = 5;
            // 
            // cognomeClienteLabel
            // 
            cognomeClienteLabel.AutoSize = true;
            cognomeClienteLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cognomeClienteLabel.ForeColor = Color.FromArgb(0, 192, 0);
            cognomeClienteLabel.Location = new Point(414, 107);
            cognomeClienteLabel.Margin = new Padding(15, 20, 0, 0);
            cognomeClienteLabel.Name = "cognomeClienteLabel";
            cognomeClienteLabel.Size = new Size(279, 35);
            cognomeClienteLabel.TabIndex = 7;
            cognomeClienteLabel.Text = "Cognome Cliente";
            // 
            // cognomeClienteTextBox
            // 
            cognomeClienteTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cognomeClienteTextBox.Location = new Point(414, 152);
            cognomeClienteTextBox.Margin = new Padding(20, 10, 20, 10);
            cognomeClienteTextBox.MaxLength = 30;
            cognomeClienteTextBox.Name = "cognomeClienteTextBox";
            cognomeClienteTextBox.Size = new Size(350, 47);
            cognomeClienteTextBox.TabIndex = 6;
            // 
            // aziendaAssociataLabel
            // 
            aziendaAssociataLabel.AutoSize = true;
            aziendaAssociataLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            aziendaAssociataLabel.ForeColor = Color.FromArgb(0, 192, 0);
            aziendaAssociataLabel.Location = new Point(20, 229);
            aziendaAssociataLabel.Margin = new Padding(15, 20, 0, 0);
            aziendaAssociataLabel.Name = "aziendaAssociataLabel";
            aziendaAssociataLabel.Size = new Size(304, 35);
            aziendaAssociataLabel.TabIndex = 20;
            aziendaAssociataLabel.Text = "Azienda associata";
            // 
            // aziendaAssociataClienteComboBox
            // 
            aziendaAssociataClienteComboBox.DropDownHeight = 300;
            aziendaAssociataClienteComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            aziendaAssociataClienteComboBox.DropDownWidth = 450;
            aziendaAssociataClienteComboBox.Font = new Font("Yu Gothic UI", 18F);
            aziendaAssociataClienteComboBox.FormattingEnabled = true;
            aziendaAssociataClienteComboBox.IntegralHeight = false;
            aziendaAssociataClienteComboBox.Location = new Point(21, 274);
            aziendaAssociataClienteComboBox.Margin = new Padding(20, 10, 20, 10);
            aziendaAssociataClienteComboBox.MaxDropDownItems = 100;
            aziendaAssociataClienteComboBox.Name = "aziendaAssociataClienteComboBox";
            aziendaAssociataClienteComboBox.Size = new Size(350, 49);
            aziendaAssociataClienteComboBox.TabIndex = 21;
            // 
            // dragAndDropFirmaLabel
            // 
            dragAndDropFirmaLabel.AllowDrop = true;
            dragAndDropFirmaLabel.BorderStyle = BorderStyle.Fixed3D;
            dragAndDropFirmaLabel.Cursor = Cursors.No;
            dragAndDropFirmaLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dragAndDropFirmaLabel.ForeColor = Color.FromArgb(0, 192, 0);
            dragAndDropFirmaLabel.Location = new Point(21, 554);
            dragAndDropFirmaLabel.Margin = new Padding(15, 10, 0, 10);
            dragAndDropFirmaLabel.Name = "dragAndDropFirmaLabel";
            dragAndDropFirmaLabel.Size = new Size(740, 229);
            dragAndDropFirmaLabel.TabIndex = 19;
            dragAndDropFirmaLabel.Text = "Trascina qui\r\nla firma digitale";
            dragAndDropFirmaLabel.TextAlign = ContentAlignment.MiddleCenter;
            dragAndDropFirmaLabel.DragDrop += dragAndDropLogoLabel_DragDrop;
            dragAndDropFirmaLabel.DragEnter += dragAndDropLogoLabel_DragEnter;
            // 
            // creaPreventivoPanel
            // 
            creaPreventivoPanel.Controls.Add(descrizionePreventivoTextBox);
            creaPreventivoPanel.Controls.Add(descrizionePreventivoLabel);
            creaPreventivoPanel.Controls.Add(clienteAssociatoPreventivoComboBox);
            creaPreventivoPanel.Controls.Add(clienteAssociatoLabel);
            creaPreventivoPanel.Controls.Add(prezzoPreventivoTextBox);
            creaPreventivoPanel.Controls.Add(creaPreventivoLabel);
            creaPreventivoPanel.Controls.Add(prezzoPreventivoLabel);
            creaPreventivoPanel.Location = new Point(24, 122);
            creaPreventivoPanel.Name = "creaPreventivoPanel";
            creaPreventivoPanel.Size = new Size(806, 807);
            creaPreventivoPanel.TabIndex = 25;
            creaPreventivoPanel.Visible = false;
            // 
            // descrizionePreventivoTextBox
            // 
            descrizionePreventivoTextBox.AcceptsReturn = true;
            descrizionePreventivoTextBox.Font = new Font("Yu Gothic UI", 18F);
            descrizionePreventivoTextBox.Location = new Point(20, 274);
            descrizionePreventivoTextBox.Margin = new Padding(20, 10, 20, 20);
            descrizionePreventivoTextBox.MaxLength = 1000;
            descrizionePreventivoTextBox.Multiline = true;
            descrizionePreventivoTextBox.Name = "descrizionePreventivoTextBox";
            descrizionePreventivoTextBox.ScrollBars = ScrollBars.Vertical;
            descrizionePreventivoTextBox.Size = new Size(741, 235);
            descrizionePreventivoTextBox.TabIndex = 13;
            // 
            // descrizionePreventivoLabel
            // 
            descrizionePreventivoLabel.AutoSize = true;
            descrizionePreventivoLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            descrizionePreventivoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            descrizionePreventivoLabel.Location = new Point(20, 229);
            descrizionePreventivoLabel.Margin = new Padding(15, 20, 0, 0);
            descrizionePreventivoLabel.Name = "descrizionePreventivoLabel";
            descrizionePreventivoLabel.Size = new Size(205, 35);
            descrizionePreventivoLabel.TabIndex = 12;
            descrizionePreventivoLabel.Text = "Descrizione";
            // 
            // clienteAssociatoPreventivoComboBox
            // 
            clienteAssociatoPreventivoComboBox.DropDownHeight = 300;
            clienteAssociatoPreventivoComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            clienteAssociatoPreventivoComboBox.DropDownWidth = 450;
            clienteAssociatoPreventivoComboBox.Font = new Font("Yu Gothic UI", 18F);
            clienteAssociatoPreventivoComboBox.FormattingEnabled = true;
            clienteAssociatoPreventivoComboBox.IntegralHeight = false;
            clienteAssociatoPreventivoComboBox.Location = new Point(410, 150);
            clienteAssociatoPreventivoComboBox.Margin = new Padding(20, 10, 20, 10);
            clienteAssociatoPreventivoComboBox.MaxDropDownItems = 100;
            clienteAssociatoPreventivoComboBox.Name = "clienteAssociatoPreventivoComboBox";
            clienteAssociatoPreventivoComboBox.Size = new Size(351, 49);
            clienteAssociatoPreventivoComboBox.TabIndex = 11;
            // 
            // clienteAssociatoLabel
            // 
            clienteAssociatoLabel.AutoSize = true;
            clienteAssociatoLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clienteAssociatoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            clienteAssociatoLabel.Location = new Point(410, 107);
            clienteAssociatoLabel.Margin = new Padding(15, 20, 0, 0);
            clienteAssociatoLabel.Name = "clienteAssociatoLabel";
            clienteAssociatoLabel.Size = new Size(135, 35);
            clienteAssociatoLabel.TabIndex = 10;
            clienteAssociatoLabel.Text = "Cliente";
            // 
            // prezzoPreventivoTextBox
            // 
            prezzoPreventivoTextBox.DecimalPlaces = 2;
            prezzoPreventivoTextBox.Font = new Font("Yu Gothic UI", 18F);
            prezzoPreventivoTextBox.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            prezzoPreventivoTextBox.Location = new Point(20, 152);
            prezzoPreventivoTextBox.Margin = new Padding(20, 10, 20, 10);
            prezzoPreventivoTextBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            prezzoPreventivoTextBox.Name = "prezzoPreventivoTextBox";
            prezzoPreventivoTextBox.Size = new Size(351, 47);
            prezzoPreventivoTextBox.TabIndex = 9;
            // 
            // creaPreventivoLabel
            // 
            creaPreventivoLabel.AutoSize = true;
            creaPreventivoLabel.Font = new Font("Stencil", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            creaPreventivoLabel.ForeColor = Color.Lime;
            creaPreventivoLabel.Location = new Point(20, 20);
            creaPreventivoLabel.Margin = new Padding(20, 20, 0, 20);
            creaPreventivoLabel.Name = "creaPreventivoLabel";
            creaPreventivoLabel.Size = new Size(687, 47);
            creaPreventivoLabel.TabIndex = 6;
            creaPreventivoLabel.Text = "INFORMAZIONI NUOVO PREVENTIVO";
            // 
            // prezzoPreventivoLabel
            // 
            prezzoPreventivoLabel.AutoSize = true;
            prezzoPreventivoLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            prezzoPreventivoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            prezzoPreventivoLabel.Location = new Point(21, 107);
            prezzoPreventivoLabel.Margin = new Padding(15, 20, 0, 0);
            prezzoPreventivoLabel.Name = "prezzoPreventivoLabel";
            prezzoPreventivoLabel.Size = new Size(124, 35);
            prezzoPreventivoLabel.TabIndex = 7;
            prezzoPreventivoLabel.Text = "Prezzo";
            // 
            // aziendeFlowLayoutPanel
            // 
            aziendeFlowLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            aziendeFlowLayoutPanel.AutoScroll = true;
            aziendeFlowLayoutPanel.BorderStyle = BorderStyle.FixedSingle;
            aziendeFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            aziendeFlowLayoutPanel.Location = new Point(872, 172);
            aziendeFlowLayoutPanel.Margin = new Padding(3, 10, 3, 3);
            aziendeFlowLayoutPanel.Name = "aziendeFlowLayoutPanel";
            aziendeFlowLayoutPanel.Padding = new Padding(10, 10, 15, 20);
            aziendeFlowLayoutPanel.Size = new Size(500, 450);
            aziendeFlowLayoutPanel.TabIndex = 26;
            aziendeFlowLayoutPanel.WrapContents = false;
            // 
            // clientiFlowLayoutPanel
            // 
            clientiFlowLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            clientiFlowLayoutPanel.AutoScroll = true;
            clientiFlowLayoutPanel.BorderStyle = BorderStyle.FixedSingle;
            clientiFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            clientiFlowLayoutPanel.Location = new Point(1378, 172);
            clientiFlowLayoutPanel.Margin = new Padding(3, 10, 3, 3);
            clientiFlowLayoutPanel.Name = "clientiFlowLayoutPanel";
            clientiFlowLayoutPanel.Padding = new Padding(10, 10, 15, 20);
            clientiFlowLayoutPanel.Size = new Size(500, 278);
            clientiFlowLayoutPanel.TabIndex = 27;
            clientiFlowLayoutPanel.WrapContents = false;
            // 
            // preventiviFlowLayoutPanel
            // 
            preventiviFlowLayoutPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            preventiviFlowLayoutPanel.AutoScroll = true;
            preventiviFlowLayoutPanel.BorderStyle = BorderStyle.FixedSingle;
            preventiviFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            preventiviFlowLayoutPanel.Location = new Point(1378, 678);
            preventiviFlowLayoutPanel.Margin = new Padding(3, 10, 3, 3);
            preventiviFlowLayoutPanel.Name = "preventiviFlowLayoutPanel";
            preventiviFlowLayoutPanel.Padding = new Padding(10, 10, 15, 20);
            preventiviFlowLayoutPanel.Size = new Size(500, 328);
            preventiviFlowLayoutPanel.TabIndex = 28;
            preventiviFlowLayoutPanel.WrapContents = false;
            // 
            // elencoAziendeLabel
            // 
            elencoAziendeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            elencoAziendeLabel.AutoSize = true;
            elencoAziendeLabel.Font = new Font("Stencil", 18F);
            elencoAziendeLabel.ForeColor = Color.White;
            elencoAziendeLabel.Location = new Point(872, 127);
            elencoAziendeLabel.Name = "elencoAziendeLabel";
            elencoAziendeLabel.Size = new Size(254, 35);
            elencoAziendeLabel.TabIndex = 30;
            elencoAziendeLabel.Text = "Elenco Aziende";
            // 
            // elencoClientiLabel
            // 
            elencoClientiLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            elencoClientiLabel.AutoSize = true;
            elencoClientiLabel.Font = new Font("Stencil", 18F);
            elencoClientiLabel.ForeColor = Color.White;
            elencoClientiLabel.Location = new Point(1378, 127);
            elencoClientiLabel.Name = "elencoClientiLabel";
            elencoClientiLabel.Size = new Size(246, 35);
            elencoClientiLabel.TabIndex = 31;
            elencoClientiLabel.Text = "Elenco Clienti";
            // 
            // dettagliAziendaLabel
            // 
            dettagliAziendaLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            dettagliAziendaLabel.AutoSize = true;
            dettagliAziendaLabel.Font = new Font("Stencil", 18F);
            dettagliAziendaLabel.ForeColor = Color.White;
            dettagliAziendaLabel.Location = new Point(872, 633);
            dettagliAziendaLabel.Name = "dettagliAziendaLabel";
            dettagliAziendaLabel.Size = new Size(285, 35);
            dettagliAziendaLabel.TabIndex = 32;
            dettagliAziendaLabel.Text = "Dettagli Azienda";
            // 
            // elencoPreventiviLabel
            // 
            elencoPreventiviLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            elencoPreventiviLabel.AutoSize = true;
            elencoPreventiviLabel.Font = new Font("Stencil", 18F);
            elencoPreventiviLabel.ForeColor = Color.White;
            elencoPreventiviLabel.Location = new Point(1378, 633);
            elencoPreventiviLabel.Name = "elencoPreventiviLabel";
            elencoPreventiviLabel.Size = new Size(306, 35);
            elencoPreventiviLabel.TabIndex = 33;
            elencoPreventiviLabel.Text = "Elenco Preventivi";
            // 
            // dettagliAziendaPanel
            // 
            dettagliAziendaPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            dettagliAziendaPanel.BorderStyle = BorderStyle.FixedSingle;
            dettagliAziendaPanel.Controls.Add(annullaModificheAziendaButton);
            dettagliAziendaPanel.Controls.Add(salvaModificheAziendaButton);
            dettagliAziendaPanel.Controls.Add(deleteAziendaButton);
            dettagliAziendaPanel.Controls.Add(editAziendaButton);
            dettagliAziendaPanel.Controls.Add(dettaglioCapTextBox);
            dettagliAziendaPanel.Controls.Add(dettaglioCapLabel);
            dettagliAziendaPanel.Controls.Add(dettaglioPaeseTextBox);
            dettagliAziendaPanel.Controls.Add(dettaglioPaeseLabel);
            dettagliAziendaPanel.Controls.Add(dettaglioCivicoTextBox);
            dettagliAziendaPanel.Controls.Add(dettaglioCivicoLabel);
            dettagliAziendaPanel.Controls.Add(dettaglioViaTextBox);
            dettagliAziendaPanel.Controls.Add(dettaglioViaLabel);
            dettagliAziendaPanel.Controls.Add(dettaglioCDirettoreTextBox);
            dettagliAziendaPanel.Controls.Add(dettaglioNDirettoreTextBox);
            dettagliAziendaPanel.Controls.Add(dettaglioAziendaTextBox);
            dettagliAziendaPanel.Controls.Add(dettaglioDirettoreLabel);
            dettagliAziendaPanel.Controls.Add(dettaglioLogoPictureBox);
            dettagliAziendaPanel.Location = new Point(872, 678);
            dettagliAziendaPanel.Margin = new Padding(3, 10, 3, 3);
            dettagliAziendaPanel.Name = "dettagliAziendaPanel";
            dettagliAziendaPanel.Padding = new Padding(10);
            dettagliAziendaPanel.Size = new Size(500, 328);
            dettagliAziendaPanel.TabIndex = 34;
            // 
            // annullaModificheAziendaButton
            // 
            annullaModificheAziendaButton.BackColor = Color.Red;
            annullaModificheAziendaButton.Cursor = Cursors.Hand;
            annullaModificheAziendaButton.Font = new Font("Stencil", 10F);
            annullaModificheAziendaButton.Location = new Point(254, 292);
            annullaModificheAziendaButton.Margin = new Padding(3, 3, 45, 3);
            annullaModificheAziendaButton.Name = "annullaModificheAziendaButton";
            annullaModificheAziendaButton.Size = new Size(150, 35);
            annullaModificheAziendaButton.TabIndex = 51;
            annullaModificheAziendaButton.Text = "Annulla";
            annullaModificheAziendaButton.UseVisualStyleBackColor = false;
            annullaModificheAziendaButton.Visible = false;
            annullaModificheAziendaButton.Click += annullaModificheAziendaButton_Click;
            // 
            // salvaModificheAziendaButton
            // 
            salvaModificheAziendaButton.BackColor = Color.Lime;
            salvaModificheAziendaButton.Cursor = Cursors.Hand;
            salvaModificheAziendaButton.Font = new Font("Stencil", 10F);
            salvaModificheAziendaButton.Location = new Point(96, 292);
            salvaModificheAziendaButton.Margin = new Padding(45, 3, 3, 3);
            salvaModificheAziendaButton.Name = "salvaModificheAziendaButton";
            salvaModificheAziendaButton.Size = new Size(150, 35);
            salvaModificheAziendaButton.TabIndex = 50;
            salvaModificheAziendaButton.Text = "CONFERMA";
            salvaModificheAziendaButton.UseVisualStyleBackColor = false;
            salvaModificheAziendaButton.Visible = false;
            salvaModificheAziendaButton.Click += salvaModificheAziendaButton_Click;
            // 
            // deleteAziendaButton
            // 
            deleteAziendaButton.BackColor = Color.FromArgb(192, 0, 0);
            deleteAziendaButton.Cursor = Cursors.Hand;
            deleteAziendaButton.Enabled = false;
            deleteAziendaButton.Font = new Font("Segoe UI", 10F);
            deleteAziendaButton.Location = new Point(452, 292);
            deleteAziendaButton.Name = "deleteAziendaButton";
            deleteAziendaButton.Size = new Size(35, 35);
            deleteAziendaButton.TabIndex = 49;
            deleteAziendaButton.UseVisualStyleBackColor = false;
            deleteAziendaButton.Click += deleteAziendaButton_Click;
            // 
            // editAziendaButton
            // 
            editAziendaButton.BackColor = Color.FromArgb(0, 192, 0);
            editAziendaButton.Cursor = Cursors.Hand;
            editAziendaButton.Enabled = false;
            editAziendaButton.Font = new Font("Segoe UI", 10F);
            editAziendaButton.Location = new Point(13, 292);
            editAziendaButton.Name = "editAziendaButton";
            editAziendaButton.Size = new Size(35, 35);
            editAziendaButton.TabIndex = 48;
            editAziendaButton.UseVisualStyleBackColor = false;
            editAziendaButton.Click += editAziendaButton_Click;
            // 
            // dettaglioCapTextBox
            // 
            dettaglioCapTextBox.Font = new Font("Yu Gothic UI", 10F);
            dettaglioCapTextBox.Location = new Point(388, 255);
            dettaglioCapTextBox.Margin = new Padding(10);
            dettaglioCapTextBox.Name = "dettaglioCapTextBox";
            dettaglioCapTextBox.ReadOnly = true;
            dettaglioCapTextBox.Size = new Size(99, 30);
            dettaglioCapTextBox.TabIndex = 47;
            // 
            // dettaglioCapLabel
            // 
            dettaglioCapLabel.AutoSize = true;
            dettaglioCapLabel.BackColor = Color.Transparent;
            dettaglioCapLabel.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dettaglioCapLabel.ForeColor = Color.Lime;
            dettaglioCapLabel.Location = new Point(388, 226);
            dettaglioCapLabel.Margin = new Padding(10);
            dettaglioCapLabel.Name = "dettaglioCapLabel";
            dettaglioCapLabel.Size = new Size(49, 28);
            dettaglioCapLabel.TabIndex = 46;
            dettaglioCapLabel.Text = "CAP";
            // 
            // dettaglioPaeseTextBox
            // 
            dettaglioPaeseTextBox.Font = new Font("Yu Gothic UI", 10F);
            dettaglioPaeseTextBox.Location = new Point(13, 255);
            dettaglioPaeseTextBox.Margin = new Padding(10);
            dettaglioPaeseTextBox.Name = "dettaglioPaeseTextBox";
            dettaglioPaeseTextBox.ReadOnly = true;
            dettaglioPaeseTextBox.Size = new Size(355, 30);
            dettaglioPaeseTextBox.TabIndex = 45;
            // 
            // dettaglioPaeseLabel
            // 
            dettaglioPaeseLabel.AutoSize = true;
            dettaglioPaeseLabel.BackColor = Color.Transparent;
            dettaglioPaeseLabel.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dettaglioPaeseLabel.ForeColor = Color.Lime;
            dettaglioPaeseLabel.Location = new Point(13, 226);
            dettaglioPaeseLabel.Margin = new Padding(10);
            dettaglioPaeseLabel.Name = "dettaglioPaeseLabel";
            dettaglioPaeseLabel.Size = new Size(65, 28);
            dettaglioPaeseLabel.TabIndex = 44;
            dettaglioPaeseLabel.Text = "Paese";
            // 
            // dettaglioCivicoTextBox
            // 
            dettaglioCivicoTextBox.Font = new Font("Yu Gothic UI", 10F);
            dettaglioCivicoTextBox.Location = new Point(388, 194);
            dettaglioCivicoTextBox.Margin = new Padding(10);
            dettaglioCivicoTextBox.Name = "dettaglioCivicoTextBox";
            dettaglioCivicoTextBox.ReadOnly = true;
            dettaglioCivicoTextBox.Size = new Size(99, 30);
            dettaglioCivicoTextBox.TabIndex = 43;
            // 
            // dettaglioCivicoLabel
            // 
            dettaglioCivicoLabel.AutoSize = true;
            dettaglioCivicoLabel.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dettaglioCivicoLabel.ForeColor = Color.Lime;
            dettaglioCivicoLabel.Location = new Point(388, 165);
            dettaglioCivicoLabel.Margin = new Padding(10);
            dettaglioCivicoLabel.Name = "dettaglioCivicoLabel";
            dettaglioCivicoLabel.Size = new Size(32, 28);
            dettaglioCivicoLabel.TabIndex = 42;
            dettaglioCivicoLabel.Text = "N.";
            // 
            // dettaglioViaTextBox
            // 
            dettaglioViaTextBox.Font = new Font("Yu Gothic UI", 10F);
            dettaglioViaTextBox.Location = new Point(13, 194);
            dettaglioViaTextBox.Margin = new Padding(10);
            dettaglioViaTextBox.Name = "dettaglioViaTextBox";
            dettaglioViaTextBox.ReadOnly = true;
            dettaglioViaTextBox.Size = new Size(355, 30);
            dettaglioViaTextBox.TabIndex = 41;
            // 
            // dettaglioViaLabel
            // 
            dettaglioViaLabel.AutoSize = true;
            dettaglioViaLabel.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dettaglioViaLabel.ForeColor = Color.Lime;
            dettaglioViaLabel.Location = new Point(13, 165);
            dettaglioViaLabel.Margin = new Padding(10);
            dettaglioViaLabel.Name = "dettaglioViaLabel";
            dettaglioViaLabel.Size = new Size(40, 28);
            dettaglioViaLabel.TabIndex = 40;
            dettaglioViaLabel.Text = "Via";
            // 
            // dettaglioCDirettoreTextBox
            // 
            dettaglioCDirettoreTextBox.Font = new Font("Yu Gothic UI", 10F);
            dettaglioCDirettoreTextBox.Location = new Point(176, 133);
            dettaglioCDirettoreTextBox.Margin = new Padding(10);
            dettaglioCDirettoreTextBox.Name = "dettaglioCDirettoreTextBox";
            dettaglioCDirettoreTextBox.ReadOnly = true;
            dettaglioCDirettoreTextBox.Size = new Size(311, 30);
            dettaglioCDirettoreTextBox.TabIndex = 39;
            // 
            // dettaglioNDirettoreTextBox
            // 
            dettaglioNDirettoreTextBox.Font = new Font("Yu Gothic UI", 10F);
            dettaglioNDirettoreTextBox.Location = new Point(176, 101);
            dettaglioNDirettoreTextBox.Margin = new Padding(10);
            dettaglioNDirettoreTextBox.Name = "dettaglioNDirettoreTextBox";
            dettaglioNDirettoreTextBox.ReadOnly = true;
            dettaglioNDirettoreTextBox.Size = new Size(311, 30);
            dettaglioNDirettoreTextBox.TabIndex = 38;
            // 
            // dettaglioAziendaTextBox
            // 
            dettaglioAziendaTextBox.Font = new Font("Yu Gothic UI", 14F);
            dettaglioAziendaTextBox.Location = new Point(176, 13);
            dettaglioAziendaTextBox.Margin = new Padding(10);
            dettaglioAziendaTextBox.Name = "dettaglioAziendaTextBox";
            dettaglioAziendaTextBox.ReadOnly = true;
            dettaglioAziendaTextBox.Size = new Size(311, 39);
            dettaglioAziendaTextBox.TabIndex = 37;
            // 
            // dettaglioDirettoreLabel
            // 
            dettaglioDirettoreLabel.AutoSize = true;
            dettaglioDirettoreLabel.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dettaglioDirettoreLabel.ForeColor = Color.Lime;
            dettaglioDirettoreLabel.Location = new Point(176, 72);
            dettaglioDirettoreLabel.Margin = new Padding(10);
            dettaglioDirettoreLabel.Name = "dettaglioDirettoreLabel";
            dettaglioDirettoreLabel.Size = new Size(113, 28);
            dettaglioDirettoreLabel.TabIndex = 36;
            dettaglioDirettoreLabel.Text = "DIRETTORE";
            // 
            // dettaglioLogoPictureBox
            // 
            dettaglioLogoPictureBox.InitialImage = (Image)resources.GetObject("dettaglioLogoPictureBox.InitialImage");
            dettaglioLogoPictureBox.Location = new Point(13, 13);
            dettaglioLogoPictureBox.Name = "dettaglioLogoPictureBox";
            dettaglioLogoPictureBox.Size = new Size(150, 150);
            dettaglioLogoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            dettaglioLogoPictureBox.TabIndex = 35;
            dettaglioLogoPictureBox.TabStop = false;
            // 
            // firmaLabel
            // 
            firmaLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            firmaLabel.AutoSize = true;
            firmaLabel.Font = new Font("Stencil", 18F);
            firmaLabel.ForeColor = Color.White;
            firmaLabel.Location = new Point(1378, 457);
            firmaLabel.Name = "firmaLabel";
            firmaLabel.Size = new Size(235, 35);
            firmaLabel.TabIndex = 35;
            firmaLabel.Text = "Firma Cliente";
            // 
            // firmaPictureBox
            // 
            firmaPictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            firmaPictureBox.BackColor = Color.White;
            firmaPictureBox.BorderStyle = BorderStyle.FixedSingle;
            firmaPictureBox.InitialImage = null;
            firmaPictureBox.Location = new Point(1378, 502);
            firmaPictureBox.Margin = new Padding(3, 10, 3, 3);
            firmaPictureBox.Name = "firmaPictureBox";
            firmaPictureBox.Size = new Size(500, 120);
            firmaPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            firmaPictureBox.TabIndex = 48;
            firmaPictureBox.TabStop = false;
            // 
            // separatoreDestroPanel
            // 
            separatoreDestroPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            separatoreDestroPanel.Location = new Point(872, -9);
            separatoreDestroPanel.Name = "separatoreDestroPanel";
            separatoreDestroPanel.Size = new Size(1029, 631);
            separatoreDestroPanel.TabIndex = 49;
            // 
            // separatoreSinistroPanel
            // 
            separatoreSinistroPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            separatoreSinistroPanel.Location = new Point(24, 925);
            separatoreSinistroPanel.Margin = new Padding(3, 0, 3, 3);
            separatoreSinistroPanel.Name = "separatoreSinistroPanel";
            separatoreSinistroPanel.Size = new Size(806, 105);
            separatoreSinistroPanel.TabIndex = 50;
            // 
            // BusinessManager
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1902, 1033);
            Controls.Add(titleLabel);
            Controls.Add(creaAziendaButton);
            Controls.Add(creaClienteButton);
            Controls.Add(creaPreventivoButton);
            Controls.Add(confermaCreazioneButton);
            Controls.Add(separatoreSinistroPanel);
            Controls.Add(creaAziendaPanel);
            Controls.Add(creaClientePanel);
            Controls.Add(creaPreventivoPanel);
            Controls.Add(firmaLabel);
            Controls.Add(firmaPictureBox);
            Controls.Add(elencoAziendeLabel);
            Controls.Add(aziendeFlowLayoutPanel);
            Controls.Add(elencoClientiLabel);
            Controls.Add(clientiFlowLayoutPanel);
            Controls.Add(separatoreDestroPanel);
            Controls.Add(dettagliAziendaLabel);
            Controls.Add(dettagliAziendaPanel);
            Controls.Add(elencoPreventiviLabel);
            Controls.Add(preventiviFlowLayoutPanel);
            Name = "BusinessManager";
            Text = "BM - Business Manager";
            creaAziendaPanel.ResumeLayout(false);
            creaAziendaPanel.PerformLayout();
            creaClientePanel.ResumeLayout(false);
            creaClientePanel.PerformLayout();
            creaPreventivoPanel.ResumeLayout(false);
            creaPreventivoPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)prezzoPreventivoTextBox).EndInit();
            dettagliAziendaPanel.ResumeLayout(false);
            dettagliAziendaPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dettaglioLogoPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)firmaPictureBox).EndInit();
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
        private Panel creaAziendaPanel;
        private Button creaAziendaButton;
        private Button creaClienteButton;
        private Button creaPreventivoButton;
        private Panel creaClientePanel;
        private Panel creaPreventivoPanel;
        private Label creaClienteLabel;
        private Label nomeClienteLabel;
        private Label cognomeClienteLabel;
        private TextBox cognomeClienteTextBox;
        private TextBox nomeClienteTextBox;
        private Label dragAndDropFirmaLabel;
        private Label aziendaAssociataLabel;
        private ComboBox aziendaAssociataClienteComboBox;
        private Label prezzoPreventivoLabel;
        private Label creaPreventivoLabel;
        private NumericUpDown prezzoPreventivoTextBox;
        private Label clienteAssociatoLabel;
        private TextBox descrizionePreventivoTextBox;
        private Label descrizionePreventivoLabel;
        private ComboBox clienteAssociatoPreventivoComboBox;
        private FlowLayoutPanel aziendeFlowLayoutPanel;
        private FlowLayoutPanel clientiFlowLayoutPanel;
        private FlowLayoutPanel preventiviFlowLayoutPanel;
        private Label elencoAziendeLabel;
        private Label elencoClientiLabel;
        private Label dettagliAziendaLabel;
        private Label elencoPreventiviLabel;
        private Panel dettagliAziendaPanel;
        private PictureBox dettaglioLogoPictureBox;
        private TextBox dettaglioNDirettoreTextBox;
        private TextBox dettaglioAziendaTextBox;
        private Label dettaglioDirettoreLabel;
        private TextBox dettaglioCDirettoreTextBox;
        private TextBox dettaglioViaTextBox;
        private Label dettaglioViaLabel;
        private TextBox dettaglioCivicoTextBox;
        private Label dettaglioCivicoLabel;
        private TextBox dettaglioPaeseTextBox;
        private Label dettaglioPaeseLabel;
        private TextBox dettaglioCapTextBox;
        private Label dettaglioCapLabel;
        private Label firmaLabel;
        private PictureBox firmaPictureBox;
        private Panel separatoreDestroPanel;
        private Panel separatoreSinistroPanel;
        private Button editAziendaButton;
        private Button deleteAziendaButton;
        private Button annullaModificheAziendaButton;
        private Button salvaModificheAziendaButton;
    }
}
