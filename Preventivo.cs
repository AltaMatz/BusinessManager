using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessManager
{
    public class Preventivo
    {
        private static int nextId = 1;      // Variabile statica comune a tutti gli oggetti preventivo
        private int id;
        private int idCliente;
        private decimal prezzo;
        private string descrizione;
        private int stato;              // 0 = IN ATTESA | 1 = ACCETTATO | 2 = RIFIUTATO
        private int idAzienda;

        public Preventivo (int idCliente, decimal prezzo, string descrizione, int idAzienda)    // COSTRUTTORE PER UTENTE
        {
            this.idCliente = idCliente;

            if (prezzo < 0)
                throw new Exception("Il prezzo del preventivo non può essere minore di 0");
            else
                this.prezzo = prezzo;

            if (descrizione == null || descrizione.Length < 1)
                this.descrizione = "Nessuna descrizione";
            else
                this.descrizione = descrizione;

            this.stato = 0;
            this.idAzienda = idAzienda;
            this.id = nextId;
            nextId++;
        }

        public Preventivo (int id, int idCliente, decimal prezzo, string descrizione, int stato, int idAzienda)    // COSTRUTTORE PER JSON
        {
            this.id = id;
            this.idCliente = idCliente;
            this.prezzo = prezzo;
            this.descrizione = descrizione;
            this.stato = stato;
            this.idAzienda = idAzienda;
            if (id >= nextId)
                nextId = id + 1;
        }

        // FUNZIONI SET
        public void setPrezzo(decimal nuovo)
        {
            if (nuovo < 0)
                throw new Exception("Il prezzo del preventivo non può essere minore di 0");
            else
                this.prezzo = nuovo;
        }
        public void setDescrizione(string nuova)
        {
            if (nuova == null || nuova.Length < 1)
                this.descrizione = "Nessuna descrizione";
            else
                this.descrizione = nuova;
        }
        public void setStato(int nuovo)
        {
            if (nuovo < 0 || nuovo > 2)
                throw new Exception("Lo stato del preventivo non è valido (valore compreso tra 0 e 2)");
            else
                this.stato = nuovo;
        }

        //FUNZIONI GET
        public int getId()
        {
            return this.id;
        }
        public int getIdCliente()
        {
            return this.idCliente;
        }
        public decimal getPrezzo()
        {
            return this.prezzo;
        }
        public string getDescrizione()
        {
            return this.descrizione;
        }
        public int getStato()
        {
            return this.stato;
        }
        public int getIdAzienda()
        {
            return this.idAzienda;
        }
    }
}
