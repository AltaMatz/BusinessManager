using System.Reflection.Emit;
using System.Text.Json;

namespace BusinessManager
{
    public partial class BusinessManager : Form
    {
        public BusinessManager()
        {
            InitializeComponent();
            // DESERIALIZZAZIONE JSON E AGGIUNTA DATI NELLE LISTE
            deserializzaAziende();
            deserializzaClienti();
        }

        // LISTE DATI (AZIENDE, CLIENTI, PREVENTIVI)
        List<Azienda> aziende = new List<Azienda>();
        List<Cliente> clienti = new List<Cliente>();
        List<Preventivo> preventivi = new List<Preventivo>();

        // LISTE PER SERIALIZZAZIONE DATI IN .JSON
        List<AziendaJson> listaSerializzazioneAzienda = new List<AziendaJson>();
        List<ClienteJson> listaSerializzazioneCliente = new List<ClienteJson>();
        List<PreventivoJson> listaSerializzazionePreventivo = new List<PreventivoJson>();

        // VARIABILI GLOBALI
        JsonSerializerOptions opzioniJson = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true }; // FORMATTAZIONE LEGGIBILE NEI JSON
        private readonly string[] estensioniValide = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp", ".tiff" }; // ESTENSIONI VALIDE PER LOGO
        private string percorsoCartellaFirma = Path.Combine("database", "firma");    // PERCORSO CARTELLA FIRMA (percorso di base + "firma")
        private string percorsoCartellaLogo = Path.Combine("database", "logo");    // PERCORSO CARTELLA LOGO (percorso di base + "logo")
        private string percorsoImmagineSelezionata = string.Empty;  // PERCORSO IMMAGINE LOGO (nel "bin")

        private void aggiornaListaAziende() // AGGIUNTA A "aziende.json" DELLE AZIENDE CREATE
        {
            for (int i=0; i< aziende.Count; i++)
            {
                listaSerializzazioneAzienda.Add(new AziendaJson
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
            string json = JsonSerializer.Serialize(listaSerializzazioneAzienda, opzioniJson);
            File.WriteAllText(destinazione, json);

            listaSerializzazioneAzienda.Clear();
        }

        private void deserializzaAziende()
        {
            string percorsoFile = Path.Combine(AppContext.BaseDirectory, "database", "aziende.json");
            if (File.Exists(percorsoFile))
            {
                string json = File.ReadAllText(percorsoFile);
                List<AziendaJson> listaAziendeJson = JsonSerializer.Deserialize<List<AziendaJson>>(json);
                foreach (var aziendaJson in listaAziendeJson)
                {
                    Azienda azienda = new Azienda(
                        aziendaJson.Id,
                        aziendaJson.NomeAzienda,
                        aziendaJson.PercorsoLogo,
                        aziendaJson.NomeDirettore,
                        aziendaJson.CognomeDirettore,
                        aziendaJson.Via,
                        aziendaJson.Civico,
                        aziendaJson.Paese,
                        aziendaJson.Cap
                    );
                    aziende.Add(azienda);
                    aggiornaComboBoxAziende(aziendaJson.Id, aziendaJson.NomeAzienda);
                }
            }
        }

        private void aggiornaComboBoxAziende(int id, string nome)
        {
            aziendaAssociataClienteComboBox.Items.Add(id + ". " + nome);
        }

        private void aggiornaListaClienti() // AGGIUNTA A "clienti.json" DEI CLIENTI CREATI
        {
            for (int i = 0; i < clienti.Count; i++)
            {
                listaSerializzazioneCliente.Add(new ClienteJson
                {
                    Id = clienti[i].getId(),
                    IdAzienda = clienti[i].getIdAzienda(),
                    Nome = clienti[i].getNome(),
                    Cognome = clienti[i].getCognome(),
                    PercorsoFirma = clienti[i].getPercorsoFirma()
                });
            }

            string destinazione = Path.Combine(AppContext.BaseDirectory, "database", "clienti.json");
            string json = JsonSerializer.Serialize(listaSerializzazioneCliente, opzioniJson);
            File.WriteAllText(destinazione, json);

            listaSerializzazioneCliente.Clear();
        }

        private void deserializzaClienti()
        {
            string percorsoFile = Path.Combine(AppContext.BaseDirectory, "database", "clienti.json");
            if (File.Exists(percorsoFile))
            {
                string json = File.ReadAllText(percorsoFile);
                List<ClienteJson> listaClientiJson = JsonSerializer.Deserialize<List<ClienteJson>>(json);
                foreach (var clienteJson in listaClientiJson)
                {
                    Cliente cliente = new Cliente(
                        clienteJson.Id,
                        clienteJson.Nome,
                        clienteJson.Cognome,
                        clienteJson.PercorsoFirma,
                        clienteJson.IdAzienda
                    );
                    clienti.Add(cliente);

                    // AGGIUNTA CLIENTE ALLA LISTA DELL'AZIENDA ASSOCIATA
                    for (int i = 0; i < aziende.Count; i++)
                    {
                        if (aziende[i].getId() == clienteJson.IdAzienda)
                        {
                            aziende[i].getClienti().Add(cliente);
                            break;
                        }
                    }
                }
            }
        }

        private void creaAzienda()  // VALIDAZIONE DATI INSERITI NUOVA AZIENDA
        {
            if (string.IsNullOrWhiteSpace(percorsoImmagineSelezionata) || !File.Exists(percorsoImmagineSelezionata))
            {
                MessageBox.Show("Logo non caricato", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nomeLogo = "logo" + Azienda.getNextId() + Path.GetExtension(percorsoImmagineSelezionata);
            string destinazioneLogo = Path.Combine(percorsoCartellaLogo, nomeLogo);

            if (!Directory.Exists(percorsoCartellaLogo))
            {
                Directory.CreateDirectory(percorsoCartellaLogo);
            }
            File.Copy(percorsoImmagineSelezionata, destinazioneLogo, true);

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

                aziende.Add(new Azienda(nomeAzienda, destinazioneLogo, nomeDirettore, cognomeDirettore, via, civico, paese, cap));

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
                aggiornaComboBoxAziende(Azienda.getNextId() - 1, nomeAzienda);
                MessageBox.Show("Azienda creata con successo", "Messaggio di conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRORE: " + ex.Message, "Errore di creazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void creaCliente()  // VALIDAZIONE DATI INSERITI NUOVO CLIENTE
        {
            if (string.IsNullOrWhiteSpace(percorsoImmagineSelezionata) || !File.Exists(percorsoImmagineSelezionata))
            {
                MessageBox.Show("Firma non caricata", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nomeFirma = "firma" + Cliente.getNextId() + Path.GetExtension(percorsoImmagineSelezionata);
            string destinazioneFirma = Path.Combine(percorsoCartellaFirma, nomeFirma);

            if (!Directory.Exists(percorsoCartellaFirma))
            {
                Directory.CreateDirectory(percorsoCartellaFirma);
            }
            File.Copy(percorsoImmagineSelezionata, destinazioneFirma, true);

            // CREAZIONE CLIENTE (CON CONTROLLO ECCEZIONI)
            try
            {
                // ASSEGNAZIONE CAMPI TESTUALI A VARIABILI LOCALI
                string nomeCliente = nomeClienteTextBox.Text;
                string cognomeCliente = cognomeClienteTextBox.Text;
                string aziendaAssociata = "";
                int idAziendaAssociata = -1;
                Azienda azienda = null;

                // VALIDAZIONE AZIENDA ASSOCIATA ED ESTRAZIONE RELATIVO ID
                if (aziendaAssociataClienteComboBox.SelectedItem == null)
                {
                    throw new Exception("Selezionare un'azienda associata al cliente");
                }
                else
                {
                    aziendaAssociata = aziendaAssociataClienteComboBox.SelectedItem.ToString()!;
                    for (int i = 0; i < aziendaAssociata.Length; i++)
                    {
                        if (aziendaAssociata[i] == '.')
                        {
                            idAziendaAssociata = int.Parse(aziendaAssociata.Substring(0, i));   // "12. Nome Azienda" --> Ricavo "12"
                            break;
                        }
                    }
                }

                // RICERCA AZIENDA ASSOCIATA IN LISTA AZIENDE
                for (int i=0; i<aziende.Count; i++)
                {
                    if (aziende[i].getId() == idAziendaAssociata)
                    {
                        azienda = aziende[i];
                        break;
                    }
                }

                // INSERIMENTO CLIENTE IN LISTA CLIENTI E IN LISTA AZIENDA ASSOCIATA
                Cliente nuovo = new Cliente(nomeCliente, cognomeCliente, destinazioneFirma, idAziendaAssociata);
                clienti.Add(nuovo);
                azienda.getClienti().Add(nuovo);

                // RESET CAMPPI TESTUALI
                dragAndDropFirmaLabel.Text = "Trascina qui\nla firma digitale";
                nomeClienteTextBox.Text = "";
                cognomeClienteTextBox.Text = "";

                aggiornaListaClienti();
                MessageBox.Show("Cliente creato con successo", "Messaggio di conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRORE: " + ex.Message, "Errore di creazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void confermaCreazioneButton_Click(object sender, EventArgs e)  // RICHIAMA FUNZIONI CREAZIONE ELEMENTI
        {
            if (creaAziendaPanel.Visible == true)
            {
                creaAzienda();
            }
            else if (creaClientePanel.Visible == true)
            {
                creaCliente();
            }
            else if (creaPreventivoPanel.Visible == true)
            {
                //creaPreventivo();
            }
        }

        private void creaAziendaButton_Click(object sender, EventArgs e)    // MOSTRA PANEL CREAZIONE AZIENDA
        {
            if (creaAziendaPanel.Visible == false)
            {
                creaAziendaPanel.Visible = true;
                confermaCreazioneButton.Visible = true;
                creaClientePanel.Visible = false;
                creaPreventivoPanel.Visible = false;
            }
            else
            {
                creaAziendaPanel.Visible = false;
                confermaCreazioneButton.Visible = false;
            }
        }

        private void creaClienteButton_Click(object sender, EventArgs e)    // MOSTRA PANEL CREAZIONE CLIENTE
        {
            if (creaClientePanel.Visible == false)
            {
                creaClientePanel.Visible = true;
                confermaCreazioneButton.Visible = true;
                creaAziendaPanel.Visible = false;
                creaPreventivoPanel.Visible = false;
            }
            else
            {
                creaClientePanel.Visible = false;
                confermaCreazioneButton.Visible = false;
            }
        }

        private void creaPreventivoButton_Click(object sender, EventArgs e) // MOSTRA PANEL CREAZIONE PREVENTIVO
        {
            if (creaPreventivoPanel.Visible == false)
            {
                creaPreventivoPanel.Visible = true;
                confermaCreazioneButton.Visible = true;
                creaClientePanel.Visible = false;
                creaAziendaPanel.Visible = false;
            }
            else
            {
                creaPreventivoPanel.Visible = false;
                confermaCreazioneButton.Visible = false;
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
                if (creaAziendaPanel.Visible)
                    dragAndDropLogoLabel.Text = "File caricato: " + Path.GetFileName(percorsoImmagineSelezionata);
                else if (creaClientePanel.Visible)
                    dragAndDropFirmaLabel.Text = "File caricato: " + Path.GetFileName(percorsoImmagineSelezionata);
            }
        }
    }
}
