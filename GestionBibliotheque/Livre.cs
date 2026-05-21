using System;

namespace GestionBibliotheque
{
    public class Livre
    {
        public int IdLivre { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int AnneePublication { get; set; }
        public string Editeur { get; set; }
        public string ISBN { get; set; }
        public string Categorie { get; set; }
        public bool Disponibilite { get; set; }

        public Livre()
        {
            Disponibilite = true;
        }

        public Livre(int idLivre, string titre, string auteur, int anneePublication,
                     string editeur, string isbn, string categorie, bool disponibilite)
        {
            IdLivre = idLivre;
            Titre = titre;
            Auteur = auteur;
            AnneePublication = anneePublication;
            Editeur = editeur;
            ISBN = isbn;
            Categorie = categorie;
            Disponibilite = disponibilite;
        }

        public string DisponibiliteTexte()
        {
            return Disponibilite ? "Disponible" : "Emprunté";
        }

        public override string ToString()
        {
            return $"[ID: {IdLivre}] {Titre} - {Auteur} ({AnneePublication}) - {DisponibiliteTexte()}";
        }
    }
}
