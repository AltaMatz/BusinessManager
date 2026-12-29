namespace BusinessManager
{
    partial class FormPreventivo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            titleLabel = new Label();
            saveButton = new Button();
            aziendaTextBox = new TextBox();
            aziendaLabel = new Label();
            clienteLabel = new Label();
            clienteTextBox = new TextBox();
            prezzoLabel = new Label();
            prezzoTextBox = new NumericUpDown();
            descrizioneLabel = new Label();
            descrizioneTextBox = new TextBox();
            statoLabel = new Label();
            statoComboBox = new ComboBox();
            cancelButton = new Button();
            deleteButton = new Button();
            lowerPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)prezzoTextBox).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            titleLabel.AutoSize = true;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Font = new Font("Stencil", 24F);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(24, 24);
            titleLabel.Margin = new Padding(15, 15, 0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(410, 47);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Dati Preventivo N.";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(0, 192, 0);
            saveButton.Cursor = Cursors.Hand;
            saveButton.FlatAppearance.BorderColor = Color.Lime;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Popup;
            saveButton.Font = new Font("Stencil", 12F);
            saveButton.Location = new Point(24, 391);
            saveButton.Margin = new Padding(15, 3, 3, 15);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(190, 35);
            saveButton.TabIndex = 51;
            saveButton.Text = "Salva Modifiche";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += saveButton_Click;
            // 
            // aziendaTextBox
            // 
            aziendaTextBox.BackColor = Color.Black;
            aziendaTextBox.BorderStyle = BorderStyle.None;
            aziendaTextBox.Font = new Font("Yu Gothic UI", 13F);
            aziendaTextBox.ForeColor = Color.White;
            aziendaTextBox.Location = new Point(149, 91);
            aziendaTextBox.Margin = new Padding(3, 3, 15, 3);
            aziendaTextBox.Name = "aziendaTextBox";
            aziendaTextBox.ReadOnly = true;
            aziendaTextBox.Size = new Size(627, 29);
            aziendaTextBox.TabIndex = 52;
            // 
            // aziendaLabel
            // 
            aziendaLabel.AutoSize = true;
            aziendaLabel.Font = new Font("Stencil", 14F);
            aziendaLabel.ForeColor = Color.FromArgb(0, 192, 0);
            aziendaLabel.Location = new Point(24, 91);
            aziendaLabel.Margin = new Padding(15, 20, 0, 0);
            aziendaLabel.Name = "aziendaLabel";
            aziendaLabel.Size = new Size(120, 29);
            aziendaLabel.TabIndex = 53;
            aziendaLabel.Text = "AZIENDA:";
            // 
            // clienteLabel
            // 
            clienteLabel.AutoSize = true;
            clienteLabel.Font = new Font("Stencil", 14F);
            clienteLabel.ForeColor = Color.FromArgb(0, 192, 0);
            clienteLabel.Location = new Point(24, 140);
            clienteLabel.Margin = new Padding(15, 20, 0, 0);
            clienteLabel.Name = "clienteLabel";
            clienteLabel.Size = new Size(116, 29);
            clienteLabel.TabIndex = 54;
            clienteLabel.Text = "CLIENTE:";
            // 
            // clienteTextBox
            // 
            clienteTextBox.BackColor = Color.Black;
            clienteTextBox.BorderStyle = BorderStyle.None;
            clienteTextBox.Font = new Font("Yu Gothic UI", 13F);
            clienteTextBox.ForeColor = Color.White;
            clienteTextBox.Location = new Point(143, 140);
            clienteTextBox.Margin = new Padding(3, 3, 15, 3);
            clienteTextBox.Name = "clienteTextBox";
            clienteTextBox.ReadOnly = true;
            clienteTextBox.Size = new Size(633, 29);
            clienteTextBox.TabIndex = 55;
            // 
            // prezzoLabel
            // 
            prezzoLabel.AutoSize = true;
            prezzoLabel.Font = new Font("Stencil", 18F);
            prezzoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            prezzoLabel.Location = new Point(24, 205);
            prezzoLabel.Margin = new Padding(15, 20, 0, 0);
            prezzoLabel.Name = "prezzoLabel";
            prezzoLabel.Size = new Size(134, 35);
            prezzoLabel.TabIndex = 56;
            prezzoLabel.Text = "PREZZO:";
            // 
            // prezzoTextBox
            // 
            prezzoTextBox.BackColor = Color.Black;
            prezzoTextBox.BorderStyle = BorderStyle.FixedSingle;
            prezzoTextBox.DecimalPlaces = 2;
            prezzoTextBox.Font = new Font("Yu Gothic UI", 16F);
            prezzoTextBox.ForeColor = Color.White;
            prezzoTextBox.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            prezzoTextBox.Location = new Point(164, 200);
            prezzoTextBox.Margin = new Padding(20, 10, 20, 10);
            prezzoTextBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            prezzoTextBox.Name = "prezzoTextBox";
            prezzoTextBox.Size = new Size(225, 43);
            prezzoTextBox.TabIndex = 57;
            // 
            // descrizioneLabel
            // 
            descrizioneLabel.AutoSize = true;
            descrizioneLabel.Font = new Font("Stencil", 14F);
            descrizioneLabel.ForeColor = Color.FromArgb(0, 192, 0);
            descrizioneLabel.Location = new Point(24, 279);
            descrizioneLabel.Margin = new Padding(15, 20, 0, 0);
            descrizioneLabel.Name = "descrizioneLabel";
            descrizioneLabel.Size = new Size(173, 29);
            descrizioneLabel.TabIndex = 58;
            descrizioneLabel.Text = "Descrizione:";
            // 
            // descrizioneTextBox
            // 
            descrizioneTextBox.AcceptsReturn = true;
            descrizioneTextBox.BackColor = Color.Black;
            descrizioneTextBox.BorderStyle = BorderStyle.FixedSingle;
            descrizioneTextBox.Font = new Font("Yu Gothic UI", 13F);
            descrizioneTextBox.ForeColor = Color.White;
            descrizioneTextBox.Location = new Point(199, 279);
            descrizioneTextBox.Margin = new Padding(20, 10, 20, 20);
            descrizioneTextBox.MaxLength = 1000;
            descrizioneTextBox.Multiline = true;
            descrizioneTextBox.Name = "descrizioneTextBox";
            descrizioneTextBox.ScrollBars = ScrollBars.Vertical;
            descrizioneTextBox.Size = new Size(577, 68);
            descrizioneTextBox.TabIndex = 59;
            // 
            // statoLabel
            // 
            statoLabel.AutoSize = true;
            statoLabel.Font = new Font("Stencil", 18F);
            statoLabel.ForeColor = Color.FromArgb(0, 192, 0);
            statoLabel.Location = new Point(424, 205);
            statoLabel.Margin = new Padding(15, 20, 0, 0);
            statoLabel.Name = "statoLabel";
            statoLabel.Size = new Size(116, 35);
            statoLabel.TabIndex = 60;
            statoLabel.Text = "STATO:";
            // 
            // statoComboBox
            // 
            statoComboBox.BackColor = Color.Black;
            statoComboBox.DropDownHeight = 300;
            statoComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statoComboBox.DropDownWidth = 450;
            statoComboBox.Font = new Font("Yu Gothic UI", 16F);
            statoComboBox.ForeColor = Color.White;
            statoComboBox.FormattingEnabled = true;
            statoComboBox.IntegralHeight = false;
            statoComboBox.Items.AddRange(new object[] { "In attesa", "Accettato", "Rifiutato" });
            statoComboBox.Location = new Point(551, 198);
            statoComboBox.MaxDropDownItems = 100;
            statoComboBox.Name = "statoComboBox";
            statoComboBox.Size = new Size(225, 45);
            statoComboBox.TabIndex = 61;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.FlatStyle = FlatStyle.Popup;
            cancelButton.Font = new Font("Stencil", 12F);
            cancelButton.Location = new Point(651, 391);
            cancelButton.Margin = new Padding(15, 3, 3, 15);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(125, 35);
            cancelButton.TabIndex = 62;
            cancelButton.Text = "Annulla";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += cancelButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.FromArgb(192, 0, 0);
            deleteButton.Cursor = Cursors.Hand;
            deleteButton.FlatStyle = FlatStyle.Popup;
            deleteButton.Font = new Font("Stencil", 12F);
            deleteButton.Location = new Point(232, 391);
            deleteButton.Margin = new Padding(15, 3, 3, 15);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(225, 35);
            deleteButton.TabIndex = 63;
            deleteButton.Text = "Elimina Preventivo";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // lowerPanel
            // 
            lowerPanel.BackColor = Color.FromArgb(20, 20, 20);
            lowerPanel.Location = new Point(-3, 370);
            lowerPanel.Name = "lowerPanel";
            lowerPanel.Size = new Size(807, 88);
            lowerPanel.TabIndex = 64;
            // 
            // FormPreventivo
            // 
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            CancelButton = cancelButton;
            ClientSize = new Size(800, 450);
            Controls.Add(cancelButton);
            Controls.Add(deleteButton);
            Controls.Add(saveButton);
            Controls.Add(lowerPanel);
            Controls.Add(statoComboBox);
            Controls.Add(statoLabel);
            Controls.Add(descrizioneTextBox);
            Controls.Add(descrizioneLabel);
            Controls.Add(prezzoTextBox);
            Controls.Add(prezzoLabel);
            Controls.Add(clienteTextBox);
            Controls.Add(clienteLabel);
            Controls.Add(aziendaLabel);
            Controls.Add(aziendaTextBox);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPreventivo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BM - Modifica preventivo";
            ((System.ComponentModel.ISupportInitialize)prezzoTextBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Button saveButton;
        private TextBox aziendaTextBox;
        private Label aziendaLabel;
        private Label clienteLabel;
        private TextBox clienteTextBox;
        private Label prezzoLabel;
        private NumericUpDown prezzoTextBox;
        private Label descrizioneLabel;
        private TextBox descrizioneTextBox;
        private Label statoLabel;
        private ComboBox statoComboBox;
        private Button cancelButton;
        private Button deleteButton;
        private Panel lowerPanel;
    }
}