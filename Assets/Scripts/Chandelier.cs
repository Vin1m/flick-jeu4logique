using UnityEngine;
/// <summary>
/// Classe qui controle le comportement du chandelier par rapport au contact du joueur
/// Active les fonctions necessaires dans le perso et le niveau
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Chandelier : ObjetInteractif
{
    /// <summary>
    /// Fonction qui gère la collision avec d'autres objets.
    /// Ici ne gère que la collision avec le joueur et active les fonctions necessaires au fonctionnement de l'objet.
    /// </summary>
    /// <param name="collision">Collider que le chandelier touche.</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonObjet); //#synthese
            collision.gameObject.GetComponent<Perso>().ToucherChandelier(_pointsObjet);
            AfficherTexteAnime("+ " + _pointsObjet);
            //Changer particules 
            if (Niveau.Instance != null) Niveau.Instance._interface.ActiverChandelierUI();
            else collision.gameObject.GetComponent<Perso>()._niveauTuto._interface.ActiverChandelierUI();
            StartCoroutine(CoroutineDetruire());
        }
    }
}
