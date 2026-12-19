using System.Reflection.Emit;

namespace BusinessManager
{
    public partial class BusinessManager : Form
    {
        public BusinessManager()
        {
            InitializeComponent();
        }

        private readonly string[] estensioniValide = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp", ".tiff" }; // ESTENSIONI VALIDE PER LOGO
        private string percorsoCartella = Path.Combine(Application.StartupPath, "logo");    // PERCORSO CARTELLA LOGO (percorso di base + "logo")
        private string percorsoImmagineSelezionata = string.Empty;  // PERCORSO IMMAGINE LOGO (nel "bin")
        private string percorsoFinale = string.Empty;  // PERCORSO FINALE LOGO (percorso cartella + immagine selezionata)

        private void confermaCreazioneButton_Click(object sender, EventArgs e)
        {
            // COSTRUZIONE PERCORSO LOGO
            try
            {
                if (!Directory.Exists(percorsoCartella))
                {
                    Directory.CreateDirectory(percorsoCartella);
                }

                string nomeLogo = "logo" + Azienda.getNextId() + Path.GetExtension(percorsoImmagineSelezionata); // FORMATO: "logo1.png"
                percorsoFinale = Path.Combine(percorsoCartella, nomeLogo);

                File.Copy(percorsoImmagineSelezionata, percorsoFinale, false);  // "FALSE" EVITA LA SOVRASCRIZIONE DEL LOGO SE CE N'E' UN ALTRO CON LO STESSO NOME
                percorsoImmagineSelezionata = string.Empty;
            } catch (Exception ex)
            {
                MessageBox.Show("Errore durante la copia del logo: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nomeAzienda = nomeAziendaTextBox.Text;
            string percorso = percorsoFinale;
            string nomeDirettore = nomeDirettoreTextBox.Text;
            string cognomeDirettore = cognomeDirettoreTextBox.Text;
            string via = viaTextBox.Text;
            int civico = Convert.ToInt32(civicoTextBox.Text);
            string paese = paeseTextBox.Text;
            string cap = capTextBox.Text;
            new Azienda(nomeAzienda, percorso, nomeDirettore, cognomeDirettore, via, civico, paese, cap);
            dragAndDropLogoLabel.Text = "Trascina qui\nil tuo logo";
        }

        private void dragAndDropLogoLabel_Click(object sender, EventArgs e)
        {
            openLogoDialog.ShowDialog();
        }

        private void dragAndDropLogoLabel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                // VALIDAZIONE ESTENSIONE
                if (files != null && files.Length == 1)
                {
                    string estensione = Path.GetExtension(files[0]).ToLower();

                    if (estensioniValide.Contains(estensione))
                    {
                        e.Effect = DragDropEffects.Copy;
                        return;
                    }
                }
            }

            e.Effect = DragDropEffects.None;
        }

        private void dragAndDropLogoLabel_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files != null && files.Length > 0)
            {
                // Salva il percorso in memoria senza ancora copiare il file
                percorsoImmagineSelezionata = files[0];

                // Aggiorna la Label con il nome del file e abilita il pulsante di salvataggio
                dragAndDropLogoLabel.Text = "File caricato: " + Path.GetFileName(percorsoImmagineSelezionata);
            }
        }
    }
}
