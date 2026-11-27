using UnityEngine;

/// <summary>
/// Classe qui affiche un gizmo autour de la salle.
/// Sert à lier les différents repères des objets spéciaux et à déterminer la taille d'une salle.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Salle : MonoBehaviour
{
    [Header("Repères")]
    [SerializeField][Tooltip("Repère de la clé dans la salle")] public Transform _repereClef;
    [SerializeField][Tooltip("Repère de la porte dans la salle")] public Transform _reperePorte;
    [SerializeField][Tooltip("Repère de la piège dans la salle")] public Transform _reperePiege;
    [SerializeField][Tooltip("Repère de la chandelle dans la salle")] public Transform _repereChandelle;
    [SerializeField][Tooltip("Repère de la position initiale de l'ennemi dans la salle")] public Transform _repereEnnemi;

    static Vector2Int _taille = new(30, 20); // taille statique d'une salle
    public Vector2Int Taille => _taille; // getter pour la taille de la salle

    /// <summary>
    /// Fonction qui dessine un gizmo aux alentours d'une salle en fonction de sa taille
    /// </summary>
    void OnDrawGizmos()
    {
        //Dessine un contour de cube aux alentours de la salle avec les dimensions d'une salle
        Gizmos.DrawWireCube(new Vector3(transform.position.x, transform.position.y, 0), new(Taille.x, Taille.y));
    }

    void Awake() //#tp4
    {
        foreach(Chandelle chandelle in GetComponentsInChildren<Chandelle>()) //#tp4
        {
            Niveau.Instance.AjouterUneChandelle();
        }
    }
}
