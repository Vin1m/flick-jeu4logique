using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
/// <summary>
/// Classe qui définit le comportement de base d'un objet intéractif.
/// Fournit plusieurs fonctions utiles au comportement d'un objet.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class ObjetInteractif : MonoBehaviour
{
    [SerializeField][Tooltip("Système de particules que l'objet émittera quand il sera récupéré ou activé")] protected ParticleSystem _particulesObjet;
    [SerializeField][Tooltip("Nombre de points que l'objet donne au joueur lorsque récupéré")] protected int _pointsObjet = 100;
    [SerializeField][Tooltip("Durée de vie en secondes du système de particule de l'objet")] protected float _dureeVieParticules = 1f;
    [SerializeField][Tooltip("Texte animé que l'objet va afficher quand il sera récolté")] protected TexteAnime _texteAnime;
    [SerializeField][Tooltip("Décalage du texte animé par rapport à l'objet")] protected Vector2 _decalage;
    [SerializeField][Tooltip("Son déclenché lorsque l'objet intéragit avec le personnage")] protected AudioClip _sonObjet; //#synthese
    [SerializeField][Tooltip("À cocher si l'objet a une lumière en tant qu'enfant")] protected bool _aLumiere; //#synthese
    /// <summary>
    /// Fonction qui déclenche la coroutine qui fait jouer les particules avant la mort de l'objet.
    /// </summary>
    /// <param name="particules">Particules à faire jouer.</param>
    /// <param name="tempsVie">Temps de vie des particules.</param>
    protected void DeclencherParticules(ParticleSystem particules, float tempsVie)
    {
        StartCoroutine(CoroutineFaireJouerParticules(particules, tempsVie));
    }
    /// <summary>
    /// Fonction qui affiche le texte animé au dessus de l'objet grâce à un décalage
    /// </summary>
    /// <param name="message">Message à afficher</param>
    protected void AfficherTexteAnime(string message)
    {
        TexteAnime texte = Instantiate(_texteAnime, transform.position + (Vector3)_decalage, Quaternion.identity, transform.parent);
        texte.ChangerTexte(message);
    }
    /// <summary>
    /// Coroutine servant à instancier le système de particules en les faisant jouer pendant une durée de vie avant de le détruire.
    /// </summary>
    /// <param name="particules">Système de particules à instancier.</param>
    /// <param name="temps">Temps avant la destruction du système de particules</param>
    /// <returns></returns>
    IEnumerator CoroutineFaireJouerParticules(ParticleSystem particules, float temps)
    {
        ParticleSystem particulesInstance = Instantiate(particules, transform.position, Quaternion.identity);
        particulesInstance.Play();
        yield return new WaitForSeconds(temps);
        Destroy(particulesInstance.gameObject);
    }
    /// <summary>
    /// Coroutine servant à détruire l'objet après bien avoir fait jouer les particules.
    /// </summary>
    /// <returns></returns>
    protected IEnumerator CoroutineDetruire()
    {
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
        if (_aLumiere) GetComponentInChildren<Light2D>().enabled = false; //#synthese
        DeclencherParticules(_particulesObjet, _dureeVieParticules);

        yield return new WaitForSeconds(_dureeVieParticules);
        Destroy(gameObject);
    }
}
