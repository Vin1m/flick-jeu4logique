using UnityEngine;

/// <summary>
/// Classe qui controle le comportement de la porte par rapport au contact du joueur
/// Active les fonctions necessaires dans le niveau.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Porte : MonoBehaviour
{
    [SerializeField][Tooltip("Son de la porte qui s'ouvre")] AudioClip _sonPorte; //#tp4
    [SerializeField][Tooltip("Sprite de la porte lorsqu'elle est ouverte")] Sprite _sprPorteOuverte;
    [SerializeField][Tooltip("Condition déterminant si la porte est ouverte")] public bool _estOuverte = false;
    Niveau _niveau;
    static SpriteRenderer _sr;
    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _estOuverte = false;
    }
    /// <summary>
    /// Fonction qui ouvre la porte.
    /// </summary>
    public void OuvrirPorte()
    {
        _sr.sprite = _sprPorteOuverte;
        _estOuverte = true;
    }
    /// <summary>
    /// Fonction qui gère la collision avec d'autres objets.
    /// Ici ne gère que la collision avec le joueur.
    /// Si la porte est ouverte lors du contact avec le joueur, on change de niveau.
    /// </summary>
    /// <param name="collision">Collider que la porte touche</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (_estOuverte && collision.gameObject.tag == "Player")
        {
            _estOuverte = false;
            if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonPorte); //#tp4
            Perso.EnleverAmeliorationsDuNiveau(); //#synthese
            _niveau = GetComponentInParent<Niveau>();
            if (_niveau != null) _niveau.ChangerNiveau();
        }
    }
}
