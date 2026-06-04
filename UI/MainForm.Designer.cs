namespace OrgRB.UI
{
    partial class MainForm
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
            this.buttonAddFiles = new System.Windows.Forms.Button();
            this.buttonBrowseFolder = new System.Windows.Forms.Button();
            this.listBoxFiles = new System.Windows.Forms.ListBox();
            this.buttonLoadKeywords = new System.Windows.Forms.Button();
            this.textBoxKeywords = new System.Windows.Forms.TextBox();
            this.buttonProcess = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonAddFiles
            // 
            this.buttonAddFiles.Location = new System.Drawing.Point(12, 12);
            this.buttonAddFiles.Name = "buttonAddFiles";
            this.buttonAddFiles.Size = new System.Drawing.Size(120, 30);
            this.buttonAddFiles.TabIndex = 0;
            this.buttonAddFiles.Text = "Ajouter fichiers";
            this.buttonAddFiles.UseVisualStyleBackColor = true;
            this.buttonAddFiles.Click += new System.EventHandler(this.buttonAddFiles_Click);
            // 
            // buttonBrowseFolder
            // 
            this.buttonBrowseFolder.Location = new System.Drawing.Point(138, 12);
            this.buttonBrowseFolder.Name = "buttonBrowseFolder";
            this.buttonBrowseFolder.Size = new System.Drawing.Size(140, 30);
            this.buttonBrowseFolder.TabIndex = 1;
            this.buttonBrowseFolder.Text = "Parcourir dossier";
            this.buttonBrowseFolder.UseVisualStyleBackColor = true;
            this.buttonBrowseFolder.Click += new System.EventHandler(this.buttonBrowseFolder_Click);
            // 
            // listBoxFiles
            // 
            this.listBoxFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBoxFiles.FormattingEnabled = true;
            this.listBoxFiles.HorizontalScrollbar = true;
            this.listBoxFiles.ItemHeight = 15;
            this.listBoxFiles.Location = new System.Drawing.Point(12, 48);
            this.listBoxFiles.Name = "listBoxFiles";
            this.listBoxFiles.Size = new System.Drawing.Size(560, 169);
            this.listBoxFiles.TabIndex = 2;
            // 
            // buttonLoadKeywords
            // 
            this.buttonLoadKeywords.Location = new System.Drawing.Point(12, 223);
            this.buttonLoadKeywords.Name = "buttonLoadKeywords";
            this.buttonLoadKeywords.Size = new System.Drawing.Size(140, 30);
            this.buttonLoadKeywords.TabIndex = 3;
            this.buttonLoadKeywords.Text = "Charger mots-clés CSV";
            this.buttonLoadKeywords.UseVisualStyleBackColor = true;
            this.buttonLoadKeywords.Click += new System.EventHandler(this.buttonLoadKeywords_Click);
            // 
            // textBoxKeywords
            // 
            this.textBoxKeywords.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxKeywords.Location = new System.Drawing.Point(158, 227);
            this.textBoxKeywords.Name = "textBoxKeywords";
            this.textBoxKeywords.ReadOnly = true;
            this.textBoxKeywords.Size = new System.Drawing.Size(414, 23);
            this.textBoxKeywords.TabIndex = 4;
            // 
            // buttonProcess
            // 
            this.buttonProcess.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonProcess.Location = new System.Drawing.Point(472, 260);
            this.buttonProcess.Name = "buttonProcess";
            this.buttonProcess.Size = new System.Drawing.Size(100, 30);
            this.buttonProcess.TabIndex = 5;
            this.buttonProcess.Text = "Traiter";
            this.buttonProcess.UseVisualStyleBackColor = true;
            this.buttonProcess.Click += new System.EventHandler(this.buttonProcess_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 302);
            this.Controls.Add(this.buttonProcess);
            this.Controls.Add(this.textBoxKeywords);
            this.Controls.Add(this.buttonLoadKeywords);
            this.Controls.Add(this.listBoxFiles);
            this.Controls.Add(this.buttonBrowseFolder);
            this.Controls.Add(this.buttonAddFiles);
            this.Name = "MainForm";
            this.Text = "OrganiserDépenses";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button buttonAddFiles = null!;
        private System.Windows.Forms.Button buttonBrowseFolder = null!;
        private System.Windows.Forms.ListBox listBoxFiles = null!;
        private System.Windows.Forms.Button buttonLoadKeywords = null!;
        private System.Windows.Forms.TextBox textBoxKeywords = null!;
        private System.Windows.Forms.Button buttonProcess = null!;
    }
}
