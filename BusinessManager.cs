using System.Reflection.Emit;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BusinessManager
{
    public partial class BusinessManager : Form
    {
        public BusinessManager()
        {
            InitializeComponent();
            dettaglioLogoPictureBox.Image = Properties.Resources.alt_image;

            // DESERIALIZZAZIONE JSON E AGGIUNTA DATI NELLE LISTE
            deserializzaAziende();
            deserializzaClienti();
            deserializzaPreventivi();

            // AGGIORNAMENTO FLP AZIENDE
            aggiornaFLPAziende();

            // SIMBOLI BOTTONI MODIFICA E CANCELLA AZIENDE
            editAziendaButton.Text = "\u270E"; //Simbolo matita
            deleteAziendaButton.Text = "\u2718"; //Simbolo X
        }

        // LISTE DATI (AZIENDE, CLIENTI, PREVENTIVI)
        private List<Azienda> aziende = new List<Azienda>();
        private List<Cliente> clienti = new List<Cliente>();
        private List<Preventivo> preventivi = new List<Preventivo>();

        // LISTE PER SERIALIZZAZIONE DATI IN .JSON
        List<AziendaJson> listaSerializzazioneAzienda = new List<AziendaJson>();
        List<ClienteJson> listaSerializzazioneCliente = new List<ClienteJson>();
        List<PreventivoJson> listaSerializzazionePreventivo = new List<PreventivoJson>();

        // VARIABILI GLOBALI
        JsonSerializerOptions opzioniJson = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true }; // FORMATTAZIONE LEGGIBILE NEI JSON
        public readonly string[] estensioniValide = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp", ".tiff" }; // ESTENSIONI VALIDE PER LOGO
        private string percorsoCartellaFirma = Path.Combine("database", "firma");    // PERCORSO CARTELLA FIRMA (percorso di base + "firma")
        private string percorsoCartellaLogo = Path.Combine("database", "logo");    // PERCORSO CARTELLA LOGO (percorso di base + "logo")
        private string percorsoImmagineSelezionata = string.Empty;  // PERCORSO IMMAGINE LOGO (nel "bin")
        public Azienda? aziendaSelezionata = null; // AZIENDA SELEZIONATA NEL FLP
        public Cliente? clienteSelezionato = null; // CLIENTE SELEZIONATO NEL FLP


        // FUNZIONI PER AZIENDE
        private void creaAzienda()  // VALIDAZIONE DATI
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

                Azienda nuovo = new Azienda(nomeAzienda, destinazioneLogo, nomeDirettore, cognomeDirettore, via, civico, paese, cap);
                aziende.Add(nuovo);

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
                aggiornaComboBoxAziende(nuovo.getId(), nomeAzienda);
                aggiungiFLPAzienda(aziende.Count - 1);
                MessageBox.Show("Azienda creata con successo", "Messaggio di conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRORE: " + ex.Message, "Errore di creazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void aggiornaListaAziende() // AGGIUNTA A "aziende.json"
        {
            for (int i = 0; i < aziende.Count; i++)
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

        private void deserializzaAziende()  // LETTURA DATI PRECEDENTI SESSIONI (costruttore json)
        {
            string percorsoFile = Path.Combine(AppContext.BaseDirectory, "database", "aziende.json");
            if (File.Exists(percorsoFile))
            {
                string json = File.ReadAllText(percorsoFile);
                List<AziendaJson> listaAziendeJson = JsonSerializer.Deserialize<List<AziendaJson>>(json);

                aziendaAssociataClienteComboBox.Items.Clear();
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

        private void aggiornaFLPAziende()
        {
            aziendeFlowLayoutPanel.Controls.Clear();
            for (int i = 0; i < aziende.Count(); i++)
            {
                aggiungiFLPAzienda(i);
            }
        }

        private void aggiungiFLPAzienda(int i)
        {
            Button riga = new Button
            {
                Text = aziende[i].getId() + ". " + aziende[i].getNomeAzienda(),
                Tag = aziende[i],
                Height = 30,
                Width = aziendeFlowLayoutPanel.ClientSize.Width - 25,   // Lascio spazio per la barra di scorrimento verticale
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 5),    // Spazio di 5 tra un button e l'altro
                Font = new Font("Yu Gothic UI", 10, FontStyle.Regular),
                ForeColor = Color.White
            };

            riga.Click += rigaAzienda_Click;
            aziendeFlowLayoutPanel.Controls.Add(riga);
        }

        private void rigaAzienda_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not Azienda azienda)
            {
                return;
            }
            else if (aziendaSelezionata == azienda)
            {
                dettaglioAziendaTextBox.Text = string.Empty;
                dettaglioNDirettoreTextBox.Text = string.Empty;
                dettaglioCDirettoreTextBox.Text = string.Empty;
                dettaglioViaTextBox.Text = string.Empty;
                dettaglioCivicoTextBox.Text = string.Empty;
                dettaglioPaeseTextBox.Text = string.Empty;
                dettaglioCapTextBox.Text = string.Empty;
                dettaglioLogoPictureBox.ImageLocation = null;
                dettaglioLogoPictureBox.Image = null;
                dettaglioLogoPictureBox.Image = Properties.Resources.alt_image;
                aziendaSelezionata = null;

                // DISATTIVAZIONE BOTTONI MODIFICA E CANCELLA
                editAziendaButton.Enabled = false;
                deleteAziendaButton.Enabled = false;

                // ALTRI FLP DA SISTEMARE
                clientiFlowLayoutPanel.Controls.Clear();
                preventiviFlowLayoutPanel.Controls.Clear();
                firmaPictureBox.Image = null;
                clienteSelezionato = null;
            }
            else
            {
                clienteSelezionato = null;
                firmaPictureBox.Image = null;

                aggiornaFLPClienti(azienda.getId());
                aggiornaFLPPreventivi(azienda.getId());
                mostraDettagliAzienda(azienda);

                // ATTIVAZIONE BOTTONI MODIFICA E CANCELLA
                editAziendaButton.Enabled = true;
                deleteAziendaButton.Enabled = true;
            }

            evidenziaRigaSelezionata(aziendeFlowLayoutPanel, aziendaSelezionata);
        }

        private void mostraDettagliAzienda(Azienda azienda)
        {
            dettaglioAziendaTextBox.Text = azienda.getNomeAzienda();
            dettaglioNDirettoreTextBox.Text = azienda.getNomeDirettore();
            dettaglioCDirettoreTextBox.Text = azienda.getCognomeDirettore();
            dettaglioViaTextBox.Text = azienda.getSedeVia();
            dettaglioCivicoTextBox.Text = azienda.getSedeCivico();
            dettaglioPaeseTextBox.Text = azienda.getSedePaese();
            dettaglioCapTextBox.Text = azienda.getSedeCAP();

            string percorsoLogo = Path.Combine(Application.StartupPath, azienda.getPercorsoLogo());
            if (File.Exists(percorsoLogo))
            {
                dettaglioLogoPictureBox.ImageLocation = percorsoLogo;
            }
            else
            {
                MessageBox.Show("ERRORE: Logo non trovato", "Errore di caricamento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            aziendaSelezionata = azienda;
        }

        private void modificaAzienda(Azienda azienda)  // VALIDAZIONE DATI
        {
            // ASSEGNAZIONE CAMPI TESTUALI A VARIABILI LOCALI
            string nomeAzienda = dettaglioAziendaTextBox.Text;
            string nomeDirettore = dettaglioNDirettoreTextBox.Text;
            string cognomeDirettore = dettaglioCDirettoreTextBox.Text;
            string via = dettaglioViaTextBox.Text;
            string civico = dettaglioCivicoTextBox.Text;
            string paese = dettaglioPaeseTextBox.Text;
            string cap = dettaglioCapTextBox.Text;
            if (percorsoImmagineSelezionata != string.Empty && File.Exists(percorsoImmagineSelezionata))
            {
                string nomeLogo = "logo" + azienda.getId() + Path.GetExtension(percorsoImmagineSelezionata);
                string destinazioneLogo = Path.Combine(percorsoCartellaLogo, nomeLogo);

                if (!Directory.Exists(percorsoCartellaLogo))
                {
                    Directory.CreateDirectory(percorsoCartellaLogo);
                }
                File.Copy(percorsoImmagineSelezionata, destinazioneLogo, true);
                azienda.setPercorsoLogo(destinazioneLogo);
            }

            azienda.setNomeAzienda(nomeAzienda);
            azienda.setNomeDirettore(nomeDirettore);
            azienda.setCognomeDirettore(cognomeDirettore);
            azienda.setSedeVia(via);
            azienda.setSedeCivico(civico);
            azienda.setSedePaese(paese);
            azienda.setSedeCAP(cap);

            aggiornaListaAziende();
            aggiornaFLPAziende();
            aziendaAssociataClienteComboBox.Items.Clear();
            for (int i = 0; i < aziende.Count; i++)
            {
                aggiornaComboBoxAziende(aziende[i].getId(), aziende[i].getNomeAzienda());
            }

            MessageBox.Show("Azienda modificata con successo", "Messaggio di conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string eliminaAzienda(Azienda azienda)
        {
            int idAzienda = azienda.getId();
            string nomeAzienda = azienda.getNomeAzienda();

            for (int i=0; i < clienti.Count; i++)
            {
                if (clienti[i].getIdAzienda() == idAzienda)
                {
                    int idCliente = clienti[i].getId();

                    for (int j = 0; j < preventivi.Count; j++)
                    {
                        if (preventivi[j].getIdCliente() == idCliente)
                        {
                            preventivi.Remove(preventivi[j]);
                            j--;
                        }
                    }

                    clienti.Remove(clienti[i]);
                    i--;
                }
            }

            aziende.Remove(azienda);
            return nomeAzienda;
        }



        // FUNZIONI PER CLIENTI
        private void creaCliente()  // VALIDAZIONE DATI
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
                for (int i = 0; i < aziende.Count; i++)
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
                aziendaAssociataClienteComboBox.SelectedIndex = -1;

                aggiornaListaClienti();
                aggiornaComboBoxClienti(Cliente.getNextId() - 1, nomeCliente, cognomeCliente, azienda.getNomeAzienda());

                if (aziendaSelezionata != null && aziendaSelezionata.getId() == idAziendaAssociata) // AGGIUNGO CLIENTE SOLO SE L'AZIENDA ASSOCIATA AL CLIENTE È QUELLA SELEZIONATA
                {
                    aggiungiFLPCliente(clienti.Count - 1);
                }

                MessageBox.Show("Cliente creato con successo", "Messaggio di conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRORE: " + ex.Message, "Errore di creazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void aggiornaListaClienti() // AGGIUNTA A "clienti.json"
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

        private void deserializzaClienti()  // LETTURA DATI PRECEDENTI SESSIONI (costruttore json)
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

                    // RICERCA NOME AZIENDA ASSOCIATA AL CLIENTE
                    int idAzienda = clienteJson.IdAzienda;
                    string nomeAzienda = "";
                    for (int i = 0; i < aziende.Count; i++)
                    {
                        if (aziende[i].getId() == idAzienda)
                        {
                            nomeAzienda = aziende[i].getNomeAzienda();
                            break;
                        }
                    }
                    aggiornaComboBoxClienti(clienteJson.Id, clienteJson.Nome, clienteJson.Cognome, nomeAzienda);
                }
            }
        }

        private void aggiornaComboBoxClienti(int id, string nome, string cognome, string azienda)
        {
            clienteAssociatoPreventivoComboBox.Items.Add(id + ". " + nome + " " + cognome + " (" + azienda + ")");
        }

        private void aggiornaFLPClienti(int idAzienda)
        {
            clientiFlowLayoutPanel.Controls.Clear();    // RIMUOVO I BUTTON PRESENTI NEL FLP
            for (int i = 0; i < clienti.Count(); i++)
            {
                if (clienti[i].getIdAzienda() == idAzienda)
                    aggiungiFLPCliente(i);
            }
        }

        private void aggiungiFLPCliente(int i)
        {
            Button riga = new Button
            {
                Text = clienti[i].getId() + ". " + clienti[i].getNome() + " " + clienti[i].getCognome(),
                Tag = clienti[i],
                Height = 30,
                Width = clientiFlowLayoutPanel.ClientSize.Width - 25,   // Lascio spazio per la barra di scorrimento verticale
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 5),    // Spazio di 5 tra un button e l'altro
                Font = new Font("Yu Gothic UI", 10, FontStyle.Regular),
                ForeColor = Color.White
            };

            riga.MouseDown += rigaCliente_MouseDown;
            clientiFlowLayoutPanel.Controls.Add(riga);
        }

        private void rigaCliente_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                rigaCliente_LeftClick(sender, e);
            }
            else if (e.Button == MouseButtons.Right)
            {
                rigaCliente_RightClick(sender, e);
            }
        }

        private void rigaCliente_LeftClick(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not Cliente cliente)
            {
                return;
            }
            else if (clienteSelezionato == cliente)
            {
                firmaPictureBox.Image = null;
                clienteSelezionato = null;
                aggiornaFLPPreventivi(cliente.getIdAzienda());
            }
            else
            {
                string percorsoFirma = Path.Combine(Application.StartupPath, cliente.getPercorsoFirma());
                if (File.Exists(percorsoFirma))
                {
                    firmaPictureBox.ImageLocation = percorsoFirma;
                }
                else
                {
                    MessageBox.Show("ERRORE: Firma non trovata", "Errore di caricamento", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                clienteSelezionato = cliente;
                aggiornaFLPPreventivi(cliente.getIdAzienda());
            }

            evidenziaRigaSelezionata(clientiFlowLayoutPanel, clienteSelezionato);
        }

        private void rigaCliente_RightClick(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not Cliente cliente)
            {
                return;
            }
            else
            {
                evidenziaRigaSelezionata(clientiFlowLayoutPanel, cliente);
                FormCliente form = new FormCliente(cliente, clienti, aziende, preventivi, estensioniValide);
                form.ShowDialog();
                evidenziaRigaSelezionata(clientiFlowLayoutPanel, null);

                aggiornaListaClienti();
                aggiornaFLPClienti(cliente.getIdAzienda());

                clienteAssociatoPreventivoComboBox.Items.Clear();
                for (int i = 0; i < clienti.Count(); i++)
                {
                    int idAzienda = clienti[i].getIdAzienda();
                    string nomeAzienda = "";

                    for (int j = 0; j < aziende.Count; j++)
                    {
                        if (aziende[j].getId() == idAzienda)
                        {
                            nomeAzienda = aziende[j].getNomeAzienda();
                            break;
                        }
                    }

                    aggiornaComboBoxClienti(clienti[i].getId(), clienti[i].getNome(), clienti[i].getCognome(), nomeAzienda);
                }

                aggiornaListaPreventivi();
                aggiornaFLPPreventivi(cliente.getIdAzienda());

                firmaPictureBox.Image = null;
            }
        }



        // FUNZIONI PER PREVENTIVI
        private void creaPreventivo()  // VALIDAZIONE DATI
        {
            // CREAZIONE PREVENTIVO (CON CONTROLLO ECCEZIONI)
            try
            {
                // ASSEGNAZIONE CAMPI TESTUALI A VARIABILI LOCALI
                decimal prezzo = decimal.Parse(prezzoPreventivoTextBox.Value.ToString());
                string descrizione = descrizionePreventivoTextBox.Text;
                string clienteAssociato = "";
                int idClienteAssociato = -1;
                Cliente cliente = null;
                int idAziendaAssociata = -1;
                Azienda azienda = null;

                // VALIDAZIONE CLIENTE ASSOCIATO ED ESTRAZIONE RELATIVO ID
                if (clienteAssociatoPreventivoComboBox.SelectedItem == null)
                {
                    throw new Exception("Selezionare un cliente associato al preventivo");
                }
                else
                {
                    clienteAssociato = clienteAssociatoPreventivoComboBox.SelectedItem.ToString()!;
                    for (int i = 0; i < clienteAssociato.Length; i++)
                    {
                        if (clienteAssociato[i] == '.')
                        {
                            idClienteAssociato = int.Parse(clienteAssociato.Substring(0, i));   // "12. Nome Cognome" --> Ricavo "12"
                            break;
                        }
                    }
                }

                // RICERCA CLIENTE ASSOCIATO IN LISTA CLIENTI
                for (int i = 0; i < clienti.Count; i++)
                {
                    if (clienti[i].getId() == idClienteAssociato)
                    {
                        cliente = clienti[i];
                        break;
                    }
                }

                // RICERCA AZIENDA ASSOCIATA AL CLIENTE
                idAziendaAssociata = cliente.getIdAzienda();
                for (int i = 0; i < aziende.Count; i++)
                {
                    if (aziende[i].getId() == idAziendaAssociata)
                    {
                        azienda = aziende[i];
                        break;
                    }
                }

                // INSERIMENTO PREVENTIVO IN LISTA PREVENTIVI E IN LISTA AZIENDA ASSOCIATA
                Preventivo nuovo = new Preventivo(idClienteAssociato, prezzo, descrizione, idAziendaAssociata);
                preventivi.Add(nuovo);
                azienda.getPreventivi().Add(nuovo);

                // RESET CAMPI TESTUALI
                prezzoPreventivoTextBox.Value = 0;
                descrizionePreventivoTextBox.Text = "";
                clienteAssociatoPreventivoComboBox.SelectedIndex = -1;

                aggiornaListaPreventivi();

                if (aziendaSelezionata != null && aziendaSelezionata.getId() == idAziendaAssociata && (clienteSelezionato == null || clienteSelezionato.getId() == idClienteAssociato)) // AGGIUNGO PREVENTIVO SOLO SE L'AZIENDA E IL CLIENTE ASSOCIATI AL PREVENTIVO SONO QUELLI SELEZIONATI
                {
                    aggiungiFLPPreventivo(preventivi.Count - 1);
                }

                MessageBox.Show("Preventivo creato con successo", "Messaggio di conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRORE: " + ex.Message, "Errore di creazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void aggiornaListaPreventivi() // AGGIUNTA A "preventivi.json"
        {
            for (int i = 0; i < preventivi.Count; i++)
            {
                listaSerializzazionePreventivo.Add(new PreventivoJson
                {
                    Id = preventivi[i].getId(),
                    IdCliente = preventivi[i].getIdCliente(),
                    Prezzo = preventivi[i].getPrezzo(),
                    Descrizione = preventivi[i].getDescrizione(),
                    Stato = preventivi[i].getStato(),
                    IdAzienda = preventivi[i].getIdAzienda()
                });
            }
            string destinazione = Path.Combine(AppContext.BaseDirectory, "database", "preventivi.json");
            string json = JsonSerializer.Serialize(listaSerializzazionePreventivo, opzioniJson);
            File.WriteAllText(destinazione, json);

            listaSerializzazionePreventivo.Clear();
        }

        private void deserializzaPreventivi()   // LETTURA DATI PRECEDENTI SESSIONI (costruttore json)
        {
            string percorsoFile = Path.Combine(AppContext.BaseDirectory, "database", "preventivi.json");
            if (File.Exists(percorsoFile))
            {
                string json = File.ReadAllText(percorsoFile);
                List<PreventivoJson> listaPreventiviJson = JsonSerializer.Deserialize<List<PreventivoJson>>(json);
                foreach (var preventivoJson in listaPreventiviJson)
                {
                    Preventivo preventivo = new Preventivo(
                        preventivoJson.Id,
                        preventivoJson.IdCliente,
                        preventivoJson.Prezzo,
                        preventivoJson.Descrizione,
                        preventivoJson.Stato,
                        preventivoJson.IdAzienda
                    );
                    preventivi.Add(preventivo);

                    // AGGIUNTA PREVENTIVO ALLA LISTA DELL'AZIENDA ASSOCIATA
                    for (int i = 0; i < aziende.Count; i++)
                    {
                        if (aziende[i].getId() == preventivoJson.IdAzienda)
                        {
                            aziende[i].getPreventivi().Add(preventivo);
                            break;
                        }
                    }
                }
            }
        }

        private void aggiornaFLPPreventivi(int idAzienda)
        {
            preventiviFlowLayoutPanel.Controls.Clear();    // RIMUOVO I BUTTON PRESENTI NEL FLP

            if (clienteSelezionato == null) // SOLO AZIENDA SELEZIONATA
            {
                for (int i = 0; i < preventivi.Count(); i++)
                {
                    if (preventivi[i].getIdAzienda() == idAzienda)
                        aggiungiFLPPreventivo(i);
                }
            }
            else                            // AZIENDA E CLIENTE SELEZIONATI
            {
                int idCliente = clienteSelezionato.getId();
                for (int i = 0; i < preventivi.Count(); i++)
                {
                    if (preventivi[i].getIdAzienda() == idAzienda && preventivi[i].getIdCliente() == idCliente)
                        aggiungiFLPPreventivo(i);
                }
            }
        }

        private void aggiungiFLPPreventivo(int i)
        {
            Button riga = new Button
            {
                Text = "Preventivo n." + preventivi[i].getId() + " - €" + preventivi[i].getPrezzo(),
                Tag = preventivi[i],
                Height = 30,
                Width = preventiviFlowLayoutPanel.ClientSize.Width - 25,   // Lascio spazio per la barra di scorrimento verticale
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 5),    // Spazio di 5 tra un button e l'altro
                Font = new Font("Yu Gothic UI", 10, FontStyle.Regular),
                ForeColor = Color.White
            };

            riga.MouseDown += rigaPreventivi_MouseDown;
            preventiviFlowLayoutPanel.Controls.Add(riga);
        }

        private void rigaPreventivi_MouseDown(object? sender, MouseEventArgs e)  // CLICK SINISTRO O DESTRO
        {
            if (e.Button == MouseButtons.Left)
            {
                rigaPreventivi_LeftClick(sender, e);
            }
            else if (e.Button == MouseButtons.Right)
            {
                rigaPreventivi_RightClick(sender, e);
            }
        }

        private void rigaPreventivi_LeftClick(object? sender, EventArgs e)  // MOSTRA FINESTRA DI DIALOGO CON DETTAGLI
        {
            if (sender is not Button btn || btn.Tag is not Preventivo preventivo)
            {
                return;
            }
            else
            {
                int idPreventivo = preventivo.getId();
                int idAzienda = preventivo.getIdAzienda();
                int idCliente = preventivo.getIdCliente();
                decimal prezzo = preventivo.getPrezzo();
                string descrizione = preventivo.getDescrizione();
                int codiceStato = preventivo.getStato();
                string azienda = "";
                string cliente = "";
                string stato = "";

                for (int i = 0; i < clienti.Count; i++)       // SALVO NOME E COGNOME DEL CLIENTE
                {
                    if (clienti[i].getId() == idCliente)
                    {
                        cliente = clienti[i].getNome() + " " + clienti[i].getCognome();
                        break;
                    }
                }

                for (int i = 0; i < aziende.Count; i++)     // SALVO NOME AZIENDA
                {
                    if (aziende[i].getId() == idAzienda)
                    {
                        azienda = aziende[i].getNomeAzienda();
                        break;
                    }
                }

                if (codiceStato == 0)                       // DECIFRO CODICE STATO DI APPROVAZIONE
                    stato = "In attesa";
                else if (codiceStato == 1)
                    stato = "Accettato";
                else if (codiceStato == 2)
                    stato = "Rifiutato";

                evidenziaRigaSelezionata(preventiviFlowLayoutPanel, preventivo);

                MessageBox.Show
                    ("ID Preventivo: " + idPreventivo +
                    "\nAzienda: " + azienda +
                    "\nCliente: " + cliente +
                    "\nPrezzo: €" + prezzo +
                    "\nDescrizione: " + descrizione +
                    "\n\nStato: " + stato,
                    "Dettagli Preventivo",                  // Intestazione
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                evidenziaRigaSelezionata(preventiviFlowLayoutPanel, null);
            }
        }

        private void rigaPreventivi_RightClick(object? sender, EventArgs e)    // MOSTRA FORM PER MODIFICARE O ELIMINARE PREVENTIVO
        {
            if (sender is not Button btn || btn.Tag is not Preventivo preventivo)
            {
                return;
            }
            else
            {
                evidenziaRigaSelezionata(preventiviFlowLayoutPanel, preventivo);
                FormPreventivo form = new FormPreventivo(preventivo, clienti, aziende, preventivi);
                form.ShowDialog();
                evidenziaRigaSelezionata(preventiviFlowLayoutPanel, null);

                aggiornaListaPreventivi();
                aggiornaFLPPreventivi(preventivo.getIdAzienda());
            }
        }



        // FUNZIONI DI INTERFACCIA
        private void evidenziaRigaSelezionata(FlowLayoutPanel pannello, object? rigaSelezionato)  // TESTO VERDE LIME PER RIGA SELEZIONATA, BIANCO PER ALTRE
        {
            foreach (Button riga in pannello.Controls.OfType<Button>())
            {
                if (riga.Tag == null)
                    riga.ForeColor = Color.White;
                else if (riga.Tag == rigaSelezionato)
                    riga.ForeColor = Color.Lime;
                else
                    riga.ForeColor = Color.White;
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
                creaPreventivo();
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

        private void editAziendaButton_Click(object sender, EventArgs e)
        {
            editAziendaButton.Enabled = false;
            deleteAziendaButton.Enabled = false;
            aziendeFlowLayoutPanel.Enabled = false;

            dettaglioLogoPictureBox.BorderStyle = BorderStyle.FixedSingle;
            dettaglioLogoPictureBox.Image = Properties.Resources.dragAndDropLogo;
            dettaglioLogoPictureBox.AllowDrop = true;
            dettaglioLogoPictureBox.DragEnter += dragAndDropLogoLabel_DragEnter;
            dettaglioLogoPictureBox.DragDrop += dragAndDropLogoLabel_DragDrop;
            dettaglioAziendaTextBox.ReadOnly = false;
            dettaglioNDirettoreTextBox.ReadOnly = false;
            dettaglioCDirettoreTextBox.ReadOnly = false;
            dettaglioViaTextBox.ReadOnly = false;
            dettaglioCivicoTextBox.ReadOnly = false;
            dettaglioPaeseTextBox.ReadOnly = false;
            dettaglioCapTextBox.ReadOnly = false;

            salvaModificheAziendaButton.Visible = true;
            salvaModificheAziendaButton.Text = "Conferma";
            annullaModificheAziendaButton.Visible = true;
            annullaModificheAziendaButton.Text = "Annulla";
        }

        private void deleteAziendaButton_Click(object sender, EventArgs e)
        {
            string azienda = "";

            DialogResult risposta = MessageBox.Show("ATTENZIONE: Sei sicuro di voler eliminare questa azienda?\nTutti i clienti e i relativi preventivi andranno persi", "Conferma eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (risposta == DialogResult.Yes)
            {
                azienda = eliminaAzienda(aziendaSelezionata);
                MessageBox.Show("Azienda '" + azienda + "' eliminata con successo", "Eliminazione completata", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // AGGIORNAMENTO PREVENTIVI
                aggiornaListaPreventivi();
                preventiviFlowLayoutPanel.Controls.Clear();

                // AGGIORNAMENTO CLIENTI
                aggiornaListaClienti();
                clienteAssociatoPreventivoComboBox.Items.Clear();
                for (int i = 0; i < clienti.Count(); i++)
                {
                    int idAzienda = clienti[i].getIdAzienda();
                    string nomeAzienda = "";
                    for (int j = 0; j < aziende.Count; j++)
                    {
                        if (aziende[j].getId() == idAzienda)
                        {
                            nomeAzienda = aziende[j].getNomeAzienda();
                            break;
                        }
                    }
                    aggiornaComboBoxClienti(clienti[i].getId(), clienti[i].getNome(), clienti[i].getCognome(), nomeAzienda);
                }
                clientiFlowLayoutPanel.Controls.Clear();

                // AGGIORNAMENTO AZIENDE
                aggiornaListaAziende();
                aggiornaFLPAziende();
                aziendaAssociataClienteComboBox.Items.Clear();
                for (int i = 0; i < aziende.Count; i++)
                {
                    aggiornaComboBoxAziende(aziende[i].getId(), aziende[i].getNomeAzienda());
                }

                // REIMPOSTAZIONE VALORI
                aziendaSelezionata = null;
                clienteSelezionato = null;
                editAziendaButton.Enabled = false;
                deleteAziendaButton.Enabled = false;
                dettaglioAziendaTextBox.Text = string.Empty;
                dettaglioNDirettoreTextBox.Text = string.Empty;
                dettaglioCDirettoreTextBox.Text = string.Empty;
                dettaglioViaTextBox.Text = string.Empty;
                dettaglioCivicoTextBox.Text = string.Empty;
                dettaglioPaeseTextBox.Text = string.Empty;
                dettaglioCapTextBox.Text = string.Empty;
                dettaglioLogoPictureBox.Image = Properties.Resources.alt_image;
                firmaPictureBox.Image = null;
            }
            else
                return;
        }

        private void annullaModificheAziendaButton_Click(object sender, EventArgs e)
        {
            salvaModificheAziendaButton.Visible = false;
            annullaModificheAziendaButton.Visible = false;

            dettaglioLogoPictureBox.BorderStyle = BorderStyle.None;
            dettaglioLogoPictureBox.AllowDrop = false;
            dettaglioLogoPictureBox.DragEnter -= dragAndDropLogoLabel_DragEnter;
            dettaglioLogoPictureBox.DragDrop -= dragAndDropLogoLabel_DragDrop;
            dettaglioAziendaTextBox.ReadOnly = true;
            dettaglioNDirettoreTextBox.ReadOnly = true;
            dettaglioCDirettoreTextBox.ReadOnly = true;
            dettaglioViaTextBox.ReadOnly = true;
            dettaglioCivicoTextBox.ReadOnly = true;
            dettaglioPaeseTextBox.ReadOnly = true;
            dettaglioCapTextBox.ReadOnly = true;

            editAziendaButton.Enabled = true;
            deleteAziendaButton.Enabled = true;
            aziendeFlowLayoutPanel.Enabled = true;

            mostraDettagliAzienda(aziendaSelezionata);
        }

        private void salvaModificheAziendaButton_Click(object sender, EventArgs e)
        {
            try
            {
                modificaAzienda(aziendaSelezionata);
                annullaModificheAziendaButton_Click(sender, e);
                evidenziaRigaSelezionata(aziendeFlowLayoutPanel, aziendaSelezionata);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRORE: " + ex.Message, "Errore di modifica", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // DRAG AND DROP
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
                if (aziendeFlowLayoutPanel.Enabled == false)
                    dettaglioLogoPictureBox.Image = Properties.Resources.dragAndDropLogoCaricato;
                else if (creaAziendaPanel.Visible)
                    dragAndDropLogoLabel.Text = "File caricato: " + Path.GetFileName(percorsoImmagineSelezionata);
                else if (creaClientePanel.Visible)
                    dragAndDropFirmaLabel.Text = "File caricato: " + Path.GetFileName(percorsoImmagineSelezionata);
            }
        }
    }
}