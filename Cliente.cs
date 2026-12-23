using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessManager
{
    public class Cliente
    {
        private static int nextId = 1;      // Variabile statica comune a tutti gli oggetti cliente
        private int id;
        private string nome;
        private string cognome;
        private string percorsoFirma;

        public Cliente (string nome, string cognome, string percorsoFirma)
        {
            if (nome == null || nome.Length < 1)
                throw new Exception("Il nome del cliente non può essere vuoto");
            else
                this.nome = nome;

            if (cognome == null || cognome.Length < 1)
                throw new Exception("Il cognome del cliente non può essere vuoto");
            else
                this.cognome = cognome;

            this.percorsoFirma = percorsoFirma;

            this.id = nextId;
            nextId++;
        }

        // FUNZIONI SET
        public void setNome(string nuovo)
        {
            if (nuovo == null || nuovo.Length < 1)
                throw new Exception("Il nome del cliente non può essere vuoto");
            else
                this.nome = nuovo;
        }
        public void setCognome(string nuovo)
        {
            if (nuovo == null || nuovo.Length < 1)
                throw new Exception("Il cognome del cliente non può essere vuoto");
            else
                this.cognome = nuovo;
        }
        public void setPercorsoFirma(string nuovo)
        {
            this.percorsoFirma = nuovo;
        }

        // FUNZIONI GET
        public int getId()
        {
            return this.id;
        }
        public static int getNextId()
        {
            return nextId;
        }
        public string getNome()
        {
            return this.nome;
        }
        public string getCognome()
        {
            return this.cognome;
        }
        public string getPercorsoFirma()
        {
            return this.percorsoFirma;
        }
    }
}
