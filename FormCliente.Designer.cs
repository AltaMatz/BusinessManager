namespace BusinessManager
{
    partial class FormCliente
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
            cancelButton = new Button();
            deleteButton = new Button();
            saveButton = new Button();
            nomeLabel = new Label();
            aziendaLabel = new Label();
            titleLabel = new Label();
            lowerPanel = new Panel();
            aziendaTextBox = new TextBox();
            cognomeLabel = new Label();
            nomeTextBox = new TextBox();
            cognomeTextBox = new TextBox();
            dragAndDropFirmaLabel = new Label();
            lowerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.FlatStyle = FlatStyle.Popup;
            cancelButton.Font = new Font("Stencil", 12F);
            cancelButton.Location = new Point(654, 20);
            cancelButton.Margin = new Padding(15, 3, 15, 15);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(125, 35);
            cancelButton.TabIndex = 69;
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
            deleteButton.Location = new Point(235, 20);
            deleteButton.Margin = new Padding(15, 3, 3, 15);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(200, 35);
            deleteButton.TabIndex = 70;
            deleteButton.Text = "Elimina Cliente";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(0, 192, 0);
            saveButton.Cursor = Cursors.Hand;
            saveButton.FlatAppearance.BorderColor = Color.Lime;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Popup;
            saveButton.Font = new Font("Stencil", 12F);
            saveButton.Location = new Point(27, 20);
            saveButton.Margin = new Padding(15, 3, 3, 15);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(190, 35);
            saveButton.TabIndex = 66;
            saveButton.Text = "Salva Modifiche";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += saveButton_Click;
            // 
            // nomeLabel
            // 
            nomeLabel.AutoSize = true;
            nomeLabel.Font = new Font("Stencil", 14F);
            nomeLabel.ForeColor = Color.FromArgb(0, 192, 0);
            nomeLabel.Location = new Point(24, 140);
            nomeLabel.Margin = new Padding(15, 20, 0, 0);
            nomeLabel.Name = "nomeLabel";
            nomeLabel.Size = new Size(85, 29);
            nomeLabel.TabIndex = 68;
            nomeLabel.Text = "NOME:";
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
            aziendaLabel.TabIndex = 67;
            aziendaLabel.Text = "AZIENDA:";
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
            titleLabel.Size = new Size(373, 47);
            titleLabel.TabIndex = 65;
            titleLabel.Text = "Dati Cliente - ID: ";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lowerPanel
            // 
            lowerPanel.BackColor = Color.FromArgb(20, 20, 20);
            lowerPanel.Controls.Add(cancelButton);
            lowerPanel.Controls.Add(saveButton);
            lowerPanel.Controls.Add(deleteButton);
            lowerPanel.Location = new Point(-3, 371);
            lowerPanel.Name = "lowerPanel";
            lowerPanel.Size = new Size(807, 88);
            lowerPanel.TabIndex = 71;
            // 
            // aziendaTextBox
            // 
            aziendaTextBox.BackColor = Color.Black;
            aziendaTextBox.BorderStyle = BorderStyle.None;
            aziendaTextBox.Font = new Font("Yu Gothic UI", 13F);
            aziendaTextBox.ForeColor = Color.White;
            aziendaTextBox.Location = new Point(147, 91);
            aziendaTextBox.Margin = new Padding(3, 3, 15, 3);
            aziendaTextBox.Name = "aziendaTextBox";
            aziendaTextBox.ReadOnly = true;
            aziendaTextBox.Size = new Size(629, 29);
            aziendaTextBox.TabIndex = 72;
            // 
            // cognomeLabel
            // 
            cognomeLabel.AutoSize = true;
            cognomeLabel.Font = new Font("Stencil", 14F);
            cognomeLabel.ForeColor = Color.FromArgb(0, 192, 0);
            cognomeLabel.Location = new Point(24, 189);
            cognomeLabel.Margin = new Padding(15, 20, 0, 0);
            cognomeLabel.Name = "cognomeLabel";
            cognomeLabel.Size = new Size(129, 29);
            cognomeLabel.TabIndex = 73;
            cognomeLabel.Text = "COGNOME:";
            // 
            // nomeTextBox
            // 
            nomeTextBox.BackColor = Color.Black;
            nomeTextBox.BorderStyle = BorderStyle.None;
            nomeTextBox.Font = new Font("Yu Gothic UI", 13F);
            nomeTextBox.ForeColor = Color.White;
            nomeTextBox.Location = new Point(112, 140);
            nomeTextBox.Margin = new Padding(3, 3, 15, 3);
            nomeTextBox.Name = "nomeTextBox";
            nomeTextBox.Size = new Size(664, 29);
            nomeTextBox.TabIndex = 74;
            // 
            // cognomeTextBox
            // 
            cognomeTextBox.BackColor = Color.Black;
            cognomeTextBox.BorderStyle = BorderStyle.None;
            cognomeTextBox.Font = new Font("Yu Gothic UI", 13F);
            cognomeTextBox.ForeColor = Color.White;
            cognomeTextBox.Location = new Point(156, 189);
            cognomeTextBox.Margin = new Padding(3, 3, 15, 3);
            cognomeTextBox.Name = "cognomeTextBox";
            cognomeTextBox.Size = new Size(620, 29);
            cognomeTextBox.TabIndex = 75;
            // 
            // dragAndDropFirmaLabel
            // 
            dragAndDropFirmaLabel.AllowDrop = true;
            dragAndDropFirmaLabel.BorderStyle = BorderStyle.Fixed3D;
            dragAndDropFirmaLabel.Cursor = Cursors.No;
            dragAndDropFirmaLabel.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dragAndDropFirmaLabel.ForeColor = Color.FromArgb(0, 192, 0);
            dragAndDropFirmaLabel.Location = new Point(24, 231);
            dragAndDropFirmaLabel.Margin = new Padding(15, 10, 0, 10);
            dragAndDropFirmaLabel.Name = "dragAndDropFirmaLabel";
            dragAndDropFirmaLabel.Size = new Size(752, 127);
            dragAndDropFirmaLabel.TabIndex = 76;
            dragAndDropFirmaLabel.Text = "Trascina qui la\r\nnuova firma digitale";
            dragAndDropFirmaLabel.TextAlign = ContentAlignment.MiddleCenter;
            dragAndDropFirmaLabel.DragDrop += dragAndDropFirmaLabel_DragDrop;
            dragAndDropFirmaLabel.DragEnter += dragAndDropFirmaLabel_DragEnter;
            // 
            // FormCliente
            // 
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            CancelButton = cancelButton;
            ClientSize = new Size(800, 450);
            Controls.Add(dragAndDropFirmaLabel);
            Controls.Add(cognomeTextBox);
            Controls.Add(nomeTextBox);
            Controls.Add(cognomeLabel);
            Controls.Add(aziendaTextBox);
            Controls.Add(lowerPanel);
            Controls.Add(nomeLabel);
            Controls.Add(aziendaLabel);
            Controls.Add(titleLabel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormCliente";
            lowerPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cancelButton;
        private Button deleteButton;
        private Button saveButton;
        private Label nomeLabel;
        private Label aziendaLabel;
        private Label titleLabel;
        private Panel lowerPanel;
        private TextBox aziendaTextBox;
        private Label cognomeLabel;
        private TextBox nomeTextBox;
        private TextBox cognomeTextBox;
        private Label dragAndDropFirmaLabel;
    }
}