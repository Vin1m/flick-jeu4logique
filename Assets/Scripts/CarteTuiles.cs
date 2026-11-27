using UnityEngine;
using UnityEngine.Tilemaps;
/// <summary>
/// Classe qui gère la probabilité d'apparence d'une Tilemap 
/// et qui colle les tuiles de celle-ci dans la TilemapFinal du niveau.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class CarteTuiles : MonoBehaviour
{
    [Range (0,100)][SerializeField][Tooltip("Probabilité sur 100 d'apparence de la tilemap dans la salle du niveau")] int _probabiliteApparence = 100; // Probabilité sérialisée en pourcentage (de 0 à 100) avec laquelle la tilemap (CarteTuiles) va apparaître dans une salle
    Tilemap _tm; // Champ de la tilemap en tant que telle
    Niveau _niveau; // Le niveau dans lequelle les tuiles seront collées (dans une tilemap)
    void Awake()
    {
        // Décalage de chaque CarteTuiles (sa position) par rapport au niveau
        Vector3Int decalage = Vector3Int.FloorToInt(transform.position);
        // Get le tilemap (pour pouvoir lui prendre ses tuiles)
        _tm = GetComponent<Tilemap>();
        // Get le script Niveau du Niveau parent pour pouvoir y coller ses tuiles
        _niveau = GetComponentInParent<Niveau>();
        // Nombre aléatoire de 0 à 100
        int _numAlea = Random.Range(0,101); 
        // Le nombre aléatoire détermine si, en fonction de la probabilité d'apparence, on colle les tuiles de la tilemap sur celle du niveau avec le décalage de la tilemap
        if (_numAlea <= _probabiliteApparence) _niveau.CollerTuiles(_tm, decalage);
        // Désactive la CarteTuiles (on en a plus besoin)
        gameObject.SetActive(false);
    }
    /// <summary>
    /// Fonction qui ne s'exécute que lorsqu'on est en mode "Stop" dans l'éditeur Unity.
    /// Ne fera pas partie du Build.
    /// Utilisée pour donner un effet de transparence proportionnel à la probabilité d'apparence du tilemap à ses tuiles.
    /// </summary>
    void OnValidate()
    {
        // Get le tilemap...
        _tm = GetComponent<Tilemap>();
        // En vérifiant qu'il n'est pas nul pour lui donner une couleur transparente en fonction de la probabilité d'apparence
        if (_tm != null) _tm.color = new Color(1f,1f,1f,(float)_probabiliteApparence/100);
    }
}
