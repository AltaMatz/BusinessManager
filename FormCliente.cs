using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BusinessManager
{
    public partial class FormCliente : Form
    {
        private List<Cliente> listaClienti = new List<Cliente>();
        private List<Preventivo> listaPreventivi = new List<Preventivo>();
        private string[] estensioniValide = new string[0];
        private string percorsoCartellaFirma = Path.Combine(AppContext.BaseDirectory, "database", "firma");    // PERCORSO CARTELLA FIRMA (percorso di base + "firma")
        private string percorsoImmagineSelezionata = string.Empty;
        private string percorsoImmagineSalvata = string.Empty;


        public FormCliente(Cliente cliente, List<Cliente> clienti, List<Azienda> aziende, List<Preventivo> preventivi, string[] estensioniValide)
        {
            InitializeComponent();
            dragAndDropFirmaLabel.Text = "Trascina qui la\nnuova firma digitale";

            listaClienti = clienti;
            listaPreventivi = preventivi;
            this.estensioniValide = estensioniValide;
            mostraDettagli(cliente, clienti, aziende);
        }

        // FUNZIONI DI VISUALIZZAZIONE, MODIFICA ED ELIMINAZIONE CLIENTE
        private void mostraDettagli(Cliente cliente, List<Cliente> clienti, List<Azienda> aziende)
        {
            int idCliente = cliente.getId();
            int idAzienda = cliente.getIdAzienda();
            string nome = cliente.getNome();
            string cognome = cliente.getCognome();
            string azienda = "";

            for (int i = 0; i < aziende.Count; i++)           // SALVO NOME AZIENDA
            {
                if (aziende[i].getId() == idAzienda)
                {
                    azienda = aziende[i].getNomeAzienda();
                    break;
                }
            }

            titleLabel.Text += idCliente;
            aziendaTextBox.Text = azienda;
            nomeTextBox.Text = nome;
            cognomeTextBox.Text = cognome;

            percorsoImmagineSalvata = cliente.getPercorsoFirma();
        }

        private void modificaCliente()
        {
            int idCliente = 0;
            string nome = nomeTextBox.Text;
            string cognome = cognomeTextBox.Text;

            idCliente = Convert.ToInt32(titleLabel.Text.Substring(19)); // RICAVO ID CLIENTE DAL TITOLO
            
            if (percorsoImmagineSelezionata != string.Empty && File.Exists(percorsoImmagineSelezionata))
            {
                string nomeFirma = "firma" + idCliente + Path.GetExtension(percorsoImmagineSelezionata);
                string percorsoDestinazione = Path.Combine(percorsoCartellaFirma, nomeFirma);

                // Crea la cartella se non esiste
                if (!Directory.Exists(percorsoCartellaFirma))
                {
                    Directory.CreateDirectory(percorsoCartellaFirma);
                }

                File.Copy(percorsoImmagineSelezionata, percorsoDestinazione, true); // Sovrascrive se esiste già
                percorsoImmagineSalvata = percorsoDestinazione;
            }

            for (int i = 0; i < listaClienti.Count; i++)
            {
                if (listaClienti[i].getId() == idCliente)
                {
                    listaClienti[i].setNome(nome);
                    listaClienti[i].setCognome(cognome);
                    listaClienti[i].setPercorsoFirma(percorsoImmagineSalvata);
                    break;
                }
            }
        }

        private void eliminaCliente(List<Preventivo> preventivi)
        {
            string titolo = titleLabel.Text;

            int idCliente = Convert.ToInt32(titolo.Substring(19)); // RICAVO ID CLIENTE DAL TITOLO

            for (int i = 0; i < listaClienti.Count; i++)        // RIMOZIONE CLIENTE
            {
                if (listaClienti[i].getId() == idCliente)
                {
                    listaClienti.RemoveAt(i);
                }

                for (int j = 0; j< preventivi.Count; j++)       // RIMOZIONE PREVENTIVI RELATIVI AL CLIENTE
                {
                    if (preventivi[j].getIdCliente() == idCliente)
                    {
                        preventivi.RemoveAt(j);
                        j--;
                    }
                }
            }
        }



        // FUNZIONI DI INTERFACCIA
        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                modificaCliente();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRORE: " + ex.Message, "Errore di modifica", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            DialogResult risposta = MessageBox.Show("ATTENZIONE: Sei sicuro di voler eliminare questo cliente?\nTutti i preventivi relativi andranno persi", "Conferma eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (risposta == DialogResult.Yes)
                eliminaCliente(listaPreventivi);
            else
                return;

            this.Close();
        }

        private void dragAndDropFirmaLabel_DragEnter(object sender, DragEventArgs e)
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

        private void dragAndDropFirmaLabel_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files != null && files.Length > 0)
            {
                // Salva il percorso in memoria senza ancora copiare il file
                percorsoImmagineSelezionata = files[0];

                // Aggiorna la Label con il nome del file e abilita il pulsante di salvataggio
                dragAndDropFirmaLabel.Text = "File caricato: " + Path.GetFileName(percorsoImmagineSelezionata);
            }
        }
    }
}
