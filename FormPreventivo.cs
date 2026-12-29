using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Security;
using System.Text;
using System.Windows.Forms;

namespace BusinessManager
{
    public partial class FormPreventivo : Form
    {
        private List<Preventivo> listaPreventivi = new List<Preventivo>();

        public FormPreventivo(Preventivo preventivo, List<Cliente> clienti, List<Azienda> aziende, List<Preventivo> preventivi)
        {
            InitializeComponent();
            listaPreventivi = preventivi;
            mostraDettagli(preventivo, clienti, aziende);
        }

        // FUNZIONI DI VISUALIZZAZIONE, MODIFICA ED ELIMINAZIONE PREVENTIVO
        private void mostraDettagli(Preventivo preventivo, List<Cliente> clienti, List<Azienda> aziende)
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

            titleLabel.Text += idPreventivo;
            aziendaTextBox.Text = azienda;
            clienteTextBox.Text = cliente;
            prezzoTextBox.Value = prezzo;
            statoComboBox.SelectedItem = stato;
            descrizioneTextBox.Text = descrizione;
        }

        private void modificaPreventivo()
        {
            string titolo = titleLabel.Text;
            decimal prezzo = prezzoTextBox.Value;
            string stato = statoComboBox.SelectedItem.ToString();
            string descrizione = descrizioneTextBox.Text;
            int idPreventivo = 0;
            int codiceStato = 0;

            if (stato == "In attesa")           // DECIFRO CODICE STATO DI APPROVAZIONE
                codiceStato = 0;
            else if (stato == "Accettato")
                codiceStato = 1;
            else if (stato == "Rifiutato")
                codiceStato = 2;

            idPreventivo = Convert.ToInt32(titolo.Substring(18));   // RICAVO ID PREVENTIVO DAL TITOLO
            // DEBUG: System.Diagnostics.Debug.WriteLine("ID PREVENTIVO: " + idPreventivo);

            for (int i = 0; i < listaPreventivi.Count; i++)
            {
                if (listaPreventivi[i].getId() == idPreventivo)
                {
                    listaPreventivi[i].setPrezzo(prezzo);
                    listaPreventivi[i].setStato(codiceStato);
                    listaPreventivi[i].setDescrizione(descrizione);
                    break;
                }
            }
        }

        private void eliminaPreventivo()
        {
            string titolo = titleLabel.Text;
            int idPreventivo = Convert.ToInt32(titolo.Substring(18));   // RICAVO ID PREVENTIVO DAL TITOLO

            for (int i = 0; i < listaPreventivi.Count; i++)
            {
                if (listaPreventivi[i].getId() == idPreventivo)
                {
                    listaPreventivi.RemoveAt(i);
                    break;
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
                modificaPreventivo();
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
            DialogResult risposta = MessageBox.Show("ATTENZIONE: Sei sicuro di voler eliminare questo preventivo?", "Conferma eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (risposta == DialogResult.Yes)
                eliminaPreventivo();
            else
                return;

            this.Close();
        }
    }
}
