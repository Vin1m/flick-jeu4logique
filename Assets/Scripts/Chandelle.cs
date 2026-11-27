using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// Classe qui controle le comportement de la chandelle par rapport au contact du joueur
/// Active la fonction necessaire dans le perso
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Chandelle : MonoBehaviour
{
    /// <summary>
    /// Fonction qui gère la collision avec d'autres objets.
    /// Ici ne gère que la collision avec le joueur :
    /// Instancie un autre joueur en désactivant l'ancien.
    /// Se détruit après contact avec le joueur.
    /// </summary>
    /// <param name="collision">Collider que la chandelle touche.</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Perso componentPerso = collision.gameObject.GetComponent<Perso>();
            componentPerso.ToucherChandelle();
            GetComponent<BoxCollider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
            GameObject nouveauPerso = Instantiate(collision.gameObject,transform.position,Quaternion.identity);
            nouveauPerso.GetComponent<Perso>().enabled = true;
            nouveauPerso.GetComponent<VieJoueur>().enabled = true;
            nouveauPerso.GetComponent<PolygonCollider2D>().enabled = true;
            nouveauPerso.GetComponent<PlayerInput>().enabled = true;
            nouveauPerso.GetComponent<AudioSource>().enabled = true;
            nouveauPerso.GetComponent<Animator>().enabled = true;
            nouveauPerso.GetComponent<Perso>().AllumerLumiere();
            nouveauPerso.GetComponent<SpriteRenderer>().color = Color.white;
            nouveauPerso.GetComponent<Perso>().ReinitialiserCameraSurPerso();
        }
    }
}
