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
        private string sedeCivico;
        private string sedePaese;
        private string sedeCAP;
        private List<Preventivo> preventivi = new List<Preventivo>();
        private List<Cliente> clienti = new List<Cliente>();

        public Azienda (string nomeAzienda, string percorsoLogo, string nomeDirettore, string cognomeDirettore, string sedeVia, string sedeCivico, string sedePaese, string sedeCAP)    // COSTRUTTORE PER UTENTE
        {
            // ----------------------------------------------------------------------
            // NOME AZIENDA
            if (nomeAzienda == null || nomeAzienda.Length < 1)
                throw new Exception("Campo 'NOME AZIENDA' incompleto");
            else
                this.nomeAzienda = nomeAzienda;
            // ----------------------------------------------------------------------
            // NOME DIRETTORE
            if (nomeDirettore == null || nomeDirettore.Length < 1)
                throw new Exception("Campo 'NOME DIRETTORE' incompleto");
            else
                this.nomeDirettore = nomeDirettore;
            // ----------------------------------------------------------------------
            // COGNOME DIRETTORE
            if (cognomeDirettore == null || cognomeDirettore.Length < 1)
                throw new Exception("Campo 'COGNOME DIRETTORE' incompleto");
            else
                this.cognomeDirettore = cognomeDirettore;
            // ----------------------------------------------------------------------
            // VIA SEDE
            if (sedeVia == null || sedeVia.Length < 1)
                throw new Exception("Campo 'VIA SEDE' incompleto");
            else
                this.sedeVia = sedeVia;
            // ----------------------------------------------------------------------
            // CIVICO SEDE
            if (sedeCivico.Length > 0)
            {
                for (int i = 0; i < sedeCivico.Length; i++)
                {
                    if (i == 0 && sedeCivico[i] == '0')
                        throw new Exception("Il campo 'CIVICO SEDE' non può iniziare con 0");
                    if (sedeCivico[i] < '0' || sedeCivico[i] > '9')
                        throw new Exception("Il campo 'CIVICO SEDE' può contenere solo cifre");
                    else
                        this.sedeCivico = sedeCivico;
                }
            }
            else
                throw new Exception("Campo 'CIVICO' incompleto");
            // ----------------------------------------------------------------------
            // PAESE SEDE
            if (sedePaese == null || sedePaese.Length < 1)
                throw new Exception("Campo 'PAESE' incompleto");
            else
                this.sedePaese = sedePaese;
            // ----------------------------------------------------------------------
            // CAP SEDE
            if (sedeCAP != null && sedeCAP.Length == 5)
                for (int i = 0; i < sedeCAP.Length; i++)
                    if (sedeCAP[i] >= '0' && sedeCAP[i] <= '9')
                        this.sedeCAP = sedeCAP;
                    else
                        throw new Exception("Il campo 'CAP' deve essere composto da 5 cifre");
            else
                throw new Exception("Campo 'CAP' incompleto");
            // ----------------------------------------------------------------------

            this.percorsoLogo = percorsoLogo;
            this.id = nextId;
            nextId++;
        }

        public Azienda(int id, string nomeAzienda, string percorsoLogo, string nomeDirettore, string cognomeDirettore, string sedeVia, string sedeCivico, string sedePaese, string sedeCAP) // COSTRUTTORE PER JSON
        {
            this.id = id;
            this.nomeAzienda = nomeAzienda;
            this.percorsoLogo = percorsoLogo;
            this.nomeDirettore = nomeDirettore;
            this.cognomeDirettore = cognomeDirettore;
            this.sedeVia = sedeVia;
            this.sedeCivico = sedeCivico;
            this.sedePaese = sedePaese;
            this.sedeCAP = sedeCAP;
            if (id >= nextId)
                nextId = id + 1;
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
        public void setSedeCivico(string nuovaSedeCivico)
        {
            if (nuovaSedeCivico == null || nuovaSedeCivico.Length < 1)
                throw new Exception("Il civico della sede non può essere vuoto");

            for (int i = 0; i < nuovaSedeCivico.Length; i++)
            {
                if (i == 0 && nuovaSedeCivico[i] == '0')
                    throw new Exception("Il civico della sede non può iniziare con 0");
                if (nuovaSedeCivico[i] < '0' || nuovaSedeCivico[i] > '9')
                    throw new Exception("Il civico della sede deve essere composto da soli numeri");
                else
                    this.sedeCivico = nuovaSedeCivico;
            }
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
        public void setPercorsoLogo(string nuovoPercorsoLogo)
        {
            this.percorsoLogo = nuovoPercorsoLogo;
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
        public string getSedeCivico()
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
