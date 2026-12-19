using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessManager
{
    public class Azienda
    {
        private static int nextId = 1;      // Variabile statica comune a tutti gli oggetti azienda
        private int id;
        private string nomeAzienda;
        private string percorsoLogo;
        private string nomeDirettore;
        private string cognomeDirettore;
        private string sedeVia;
        private int sedeCivico;
        private string sedePaese;
        private string sedeCAP;
        private List<Preventivo> preventivi = new List<Preventivo>();
        private List<Cliente> clienti = new List<Cliente>();

        public Azienda (string nomeAzienda, string percorsoLogo, string nomeDirettore, string cognomeDirettore, string sedeVia, int sedeCivico, string sedePaese, string sedeCAP)
        {
            if (nomeAzienda == null || nomeAzienda.Length < 1)
                throw new Exception("Il nome dell'azienda non può essere vuoto");
            else
                this.nomeAzienda = nomeAzienda;

            this.percorsoLogo = percorsoLogo;

            if (nomeDirettore == null || nomeDirettore.Length < 1)
                throw new Exception("Il nome del direttore non può essere vuoto");
            else
                this.nomeDirettore = nomeDirettore;

            if (cognomeDirettore == null || cognomeDirettore.Length < 1)
                throw new Exception("Il cognome del direttore non può essere vuoto");
            else
                this.cognomeDirettore = cognomeDirettore;

            if (sedeVia == null || sedeVia.Length < 1)
                throw new Exception("La via della sede non può essere vuota");
            else
                this.sedeVia = sedeVia;

            if (sedeCivico < 1)
                throw new Exception("Il civico della sede non può essere minore di 1");
            else
                this.sedeCivico = sedeCivico;

            if (sedePaese == null || sedePaese.Length < 1)
                throw new Exception("Il paese della sede non può essere vuoto");
            else
                this.sedePaese = sedePaese;

            if (sedeCAP != null && sedeCAP.Length == 5)
                this.sedeCAP = sedeCAP;
            else
                throw new Exception("Il CAP della sede deve essere composto da 5 cifre");

            this.id = nextId;
            nextId++;
        }

        // FUNZIONI SET
        public void setNomeAzienda(string nuovoNomeAzienda)
        {
            if (nuovoNomeAzienda == null || nuovoNomeAzienda.Length < 1)
                throw new Exception("Il nome dell'azienda non può essere vuoto");
            else
                this.nomeAzienda = nuovoNomeAzienda;
        }
        public void setNomeDirettore(string nuovoNomeDirettore)
        {
            if (nuovoNomeDirettore == null || nuovoNomeDirettore.Length < 1)
                throw new Exception("Il nome del direttore non può essere vuoto");
            else
                this.nomeDirettore = nuovoNomeDirettore;
        }
        public void setCognomeDirettore(string nuovoCognomeDirettore)
        {
            if (nuovoCognomeDirettore == null || nuovoCognomeDirettore.Length < 1)
                throw new Exception("Il cognome del direttore non può essere vuoto");
            else
                this.cognomeDirettore = nuovoCognomeDirettore;
        }
        public void setSedeVia(string nuovaSedeVia)
        {
            if (nuovaSedeVia == null || nuovaSedeVia.Length < 1)
                throw new Exception("La via della sede non può essere vuota");
            else
                this.sedeVia = nuovaSedeVia;
        }
        public void setSedeCivico(int nuovaSedeCivico)
        {
            if (nuovaSedeCivico < 1)
                throw new Exception("Il civico della sede non può essere minore di 1");
            else
                this.sedeCivico = nuovaSedeCivico;
        }
        public void setSedePaese(string nuovaSedePaese)
        {
            if (nuovaSedePaese == null || nuovaSedePaese.Length < 1)
                throw new Exception("Il paese della sede non può essere vuoto");
            else
                this.sedePaese = nuovaSedePaese;
        }
        public void setSedeCAP(string nuovaSedeCAP)
        {
            if (nuovaSedeCAP != null && nuovaSedeCAP.Length == 5)
                this.sedeCAP = nuovaSedeCAP;
            else
                throw new Exception("Il CAP della sede deve essere composto da 5 cifre");
        }

        // FUNZIONI GET
        public static int getNextId()
        {
            return nextId;
        }
        public int getId()
        {
            return this.id;
        }
        public string getNomeAzienda()
        {
            return this.nomeAzienda;
        }
        public string getPercorsoLogo()
        {
            return this.percorsoLogo;
        }
        public string getNomeDirettore()
        {
            return this.nomeDirettore;
        }
        public string getCognomeDirettore()
        {
            return this.cognomeDirettore;
        }
        public string getSedeVia()
        {
            return this.sedeVia;
        }
        public int getSedeCivico()
        {
            return this.sedeCivico;
        }
        public string getSedePaese()
        {
            return this.sedePaese;
        }
        public string getSedeCAP()
        {
            return this.sedeCAP;
        }
        public List<Preventivo> getPreventivi()
        {
            return this.preventivi;
        }
        public List<Cliente> getClienti()
        {
            return this.clienti;
        }
    }
}
