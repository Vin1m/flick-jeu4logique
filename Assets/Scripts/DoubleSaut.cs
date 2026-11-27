using UnityEngine;
/// <summary>
/// Classe qui controle le comportement du double saut par rapport au contact du joueur
/// Active les fonctions necessaires dans le perso et le niveau
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class DoubleSaut : ObjetInteractif
{
    /// <summary>
    /// Fonction qui gère la collision avec d'autres objets.
    /// Ici ne gère que la collision avec le joueur et active les fonctions necessaires au fonctionnement de l'objet.
    /// Active le double saut et son son au contact du joueur et se détruit après.
    /// </summary>
    /// <param name="collision">Collider que l'objet double saut touche</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonObjet); //#synthese
            collision.gameObject.GetComponent<Perso>().ToucherDoubleSaut(_pointsObjet);
            AfficherTexteAnime("+ " + _pointsObjet);
            if (Niveau.Instance != null) Niveau.Instance._interface.ChangerImageDoubleSaut();
            else collision.gameObject.GetComponent<Perso>()._niveauTuto._interface.ChangerImageDoubleSaut();
            StartCoroutine(CoroutineDetruire());
        }
    }
}
