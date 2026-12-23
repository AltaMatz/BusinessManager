using System.Reflection.Emit;
using System.Text.Json;

namespace BusinessManager
{
    public partial class BusinessManager : Form
    {
        public BusinessManager()
        {
            InitializeComponent();
        }

        List<Azienda> aziende = new List<Azienda>();
        List<AziendaJson> listaSerializzazione = new List<AziendaJson>();
        JsonSerializerOptions opzioniJson = new JsonSerializerOptions { WriteIndented = true }; // FORMATTAZIONE LEGGIBILE NEI JSON
        private readonly string[] estensioniValide = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp", ".tiff" }; // ESTENSIONI VALIDE PER LOGO
        private string percorsoCartella = Path.Combine("database", "logo");    // PERCORSO CARTELLA LOGO (percorso di base + "logo")
        private string percorsoImmagineSelezionata = string.Empty;  // PERCORSO IMMAGINE LOGO (nel "bin")
        private string percorsoFinale = string.Empty;  // PERCORSO FINALE LOGO (percorso cartella + immagine selezionata)

        private void aggiornaListaAziende() // AGGIUNTA AD "aziende.json" DELLE AZIENDE CREATE
        {
            listaSerializzazione.Clear();

            for (int i=0; i< aziende.Count; i++)
            {
                listaSerializzazione.Add(new AziendaJson
                {
                    Id = aziende[i].getId(),
                    NomeAzienda = aziende[i].getNomeAzienda(),
                    PercorsoLogo = aziende[i].getPercorsoLogo(),
                    NomeDirettore = aziende[i].getNomeDirettore(),
                    CognomeDirettore = aziende[i].getCognomeDirettore(),
                    Via = aziende[i].getSedeVia(),
                    Civico = aziende[i].getSedeCivico(),
                    Paese = aziende[i].getSedePaese(),
                    Cap = aziende[i].getSedeCAP()
                });
            }

            string destinazione = Path.Combine(AppContext.BaseDirectory, "database", "aziende.json");
            string json = JsonSerializer.Serialize(listaSerializzazione, opzioniJson);
            File.WriteAllText(destinazione, json);
        }

        private void confermaCreazioneButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(percorsoImmagineSelezionata) || !File.Exists(percorsoImmagineSelezionata))
            {
                MessageBox.Show("Logo non caricato", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nomeLogo = "logo" + Azienda.getNextId() + Path.GetExtension(percorsoImmagineSelezionata);
            string destinazioneLogo = Path.Combine(percorsoCartella, nomeLogo);
            if (!Directory.Exists(percorsoCartella))
            {
                Directory.CreateDirectory(percorsoCartella);
            }

            File.Copy(percorsoImmagineSelezionata, destinazioneLogo, true);
            percorsoFinale = destinazioneLogo;

            // CREAZIONE AZIENDA (CON CONTROLLO ECCEZIONI)
            try
            {
                // ASSEGNAZIONE CAMPI TESTUALI A VARIABILI LOCALI
                string nomeAzienda = nomeAziendaTextBox.Text;
                string nomeDirettore = nomeDirettoreTextBox.Text;
                string cognomeDirettore = cognomeDirettoreTextBox.Text;
                string via = viaTextBox.Text;
                string civico = civicoTextBox.Text;
                string paese = paeseTextBox.Text;
                string cap = capTextBox.Text;

                aziende.Add(new Azienda(nomeAzienda, percorsoFinale, nomeDirettore, cognomeDirettore, via, civico, paese, cap));

                // RESET CAMPPI TESTUALI
                percorsoImmagineSelezionata = string.Empty;
                dragAndDropLogoLabel.Text = "Trascina qui\nil tuo logo";
                nomeAziendaTextBox.Text = "";
                nomeDirettoreTextBox.Text = "";
                cognomeDirettoreTextBox.Text = "";
                viaTextBox.Text = "";
                civicoTextBox.Text = "";
                paeseTextBox.Text = "";
                capTextBox.Text = "";

                aggiornaListaAziende();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Compilazione campi errata o non completa: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void creaAziendaButton_Click(object sender, EventArgs e)
        {
            if (creaAziendaPanel.Visible == false)
            {
                creaAziendaPanel.Visible = true;
                creaClientePanel.Visible = false;
                creaPreventivoPanel.Visible = false;
            }
            else
            {
                creaAziendaPanel.Visible = false;
            }
        }

        private void creaClienteButton_Click(object sender, EventArgs e)
        {
            if (creaClientePanel.Visible == false)
            {
                creaClientePanel.Visible = true;
                creaAziendaPanel.Visible = false;
                creaPreventivoPanel.Visible = false;
            }
            else
            {
                creaClientePanel.Visible = false;
            }
        }

        private void creaPreventivoButton_Click(object sender, EventArgs e)
        {
            if (creaPreventivoPanel.Visible == false)
            {
                creaPreventivoPanel.Visible = true;
                creaClientePanel.Visible = false;
                creaAziendaPanel.Visible = false;
            }
            else
            {
                creaPreventivoPanel.Visible = false;
            }
        }
    }
}
