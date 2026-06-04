using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace OrgRB.UI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            listBoxFiles.AllowDrop = true;
            listBoxFiles.DragEnter += ListBoxFiles_DragEnter;
            listBoxFiles.DragDrop += ListBoxFiles_DragDrop;
        }

        private void ListBoxFiles_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data!.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private void ListBoxFiles_DragDrop(object? sender, DragEventArgs e)
        {
            var files = e.Data!.GetData(DataFormats.FileDrop) as string[];
            if (files != null)
            {
                AddPaths(files);
            }
        }

        private void buttonAddFiles_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "PDF Files|*.pdf|All files|*.*";
            ofd.Multiselect = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                AddPaths(ofd.FileNames);
            }
        }

        private void buttonBrowseFolder_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                var pdfs = Directory.GetFiles(fbd.SelectedPath, "*.pdf", SearchOption.AllDirectories);
                AddPaths(pdfs);
            }
        }

        private void AddPaths(string[] paths)
        {
            foreach (var p in paths)
            {
                if (!listBoxFiles.Items.Contains(p)) listBoxFiles.Items.Add(p);
            }
        }

        private void buttonLoadKeywords_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "CSV Files|*.csv|All files|*.*";
            ofd.Multiselect = false;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                textBoxKeywords.Text = ofd.FileName;
            }
        }

        private void buttonProcess_Click(object sender, EventArgs e)
        {
            if (listBoxFiles.Items.Count == 0)
            {
                MessageBox.Show("Aucun fichier sélectionné.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new FolderBrowserDialog();
            sfd.Description = "Choisir dossier de sortie pour les CSV";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var outDir = sfd.SelectedPath;

            // Récupère la liste de fichiers sélectionnés
            var files = listBoxFiles.Items.Cast<string>().ToArray();

            try
            {
                var all = new System.Collections.Generic.List<Data.Transaction>();
                foreach (var f in files)
                {
                    var tx = Services.PdfProcessor.ProcessPdf(f);
                    all.AddRange(tx);
                }

                // Appliquer mots-clés et exporter
                var keywordsPath = string.IsNullOrWhiteSpace(textBoxKeywords.Text) ? string.Empty : textBoxKeywords.Text;
                Services.PdfProcessor.ApplyKeywordsAndExport(all, keywordsPath, outDir);

                MessageBox.Show("Traitement terminé. CSV exportés.", "Terminé", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du traitement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateEmptyCsv(string path)
        {
            var header = "Type;Dépense;Revenu";
            File.WriteAllText(path, header + Environment.NewLine);
        }
    }
}
