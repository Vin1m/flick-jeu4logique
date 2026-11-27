using UnityEngine;
/// <summary>
/// Classe qui contrôle le comportement du joyau par rapport au contact du joueur
/// Active la fonction nécessaire dans le perso
/// Redonne un peu de joueur au contact
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Joyaux : ObjetInteractif
{
    [SerializeField][Tooltip("Vie redonné au joueur après avoir récupéré l'objet")] float _vieRedonneParObjet = 5f;

    /// <summary>
    /// Fonction qui gère la collision avec d'autres objets.
    /// Ici ne gère que la collision avec le joueur et se détruit après.
    /// Redonne un peu de vie au joueur lors du contact.
    /// </summary>
    /// <param name="collision">Collider que la clé touche</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonObjet,Random.Range(0.8f,1.2f)); //#synthese
            collision.gameObject.GetComponent<Perso>().ToucherJoyaux(_pointsObjet, _vieRedonneParObjet);
            AfficherTexteAnime("+ " + _pointsObjet);
            StartCoroutine(CoroutineDetruire());
        }
    }
}
