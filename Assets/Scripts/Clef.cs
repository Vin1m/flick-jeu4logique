using UnityEngine;
/// <summary>
/// Classe qui controle le comportement de la clé par rapport au contact du joueur
/// Active les fonctions necessaires dans le perso et le niveau
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Clef : ObjetInteractif
{
    /// <summary>
    /// Fonction qui gère la collision avec d'autres objets.
    /// Ici ne gère que la collision avec le joueur et active les fonctions necessaires au fonctionnement de l'objet.
    /// Ouvre la porte et active son son au contact du joueur et se détruit après.
    /// </summary>
    /// <param name="collision">Collider que la clé touche</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonObjet); //#tp4 //#synthese
            collision.gameObject.GetComponent<Perso>().ToucherClef(_pointsObjet);
            AfficherTexteAnime("+ " + _pointsObjet);
            Niveau niveau = GetComponentInParent<Niveau>();
            if (niveau == null) niveau = GetComponentInParent<NiveauTutoriel>(); //#tp4
            niveau.OuvrirPorte();
            if (Niveau.Instance != null) Niveau.Instance._interface.ChangerImageCle();
            else collision.gameObject.GetComponent<Perso>()._niveauTuto._interface.ChangerImageCle();
            StartCoroutine(CoroutineDetruire());
        }
    }

}
