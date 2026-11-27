using TMPro;
using UnityEngine;
/// <summary>
/// Petite classe utilitaire servant à afficher du texte dans un champ.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class TexteAnime : MonoBehaviour
{
    [SerializeField][Tooltip("Champ dans lequel afficher le texte")] TextMeshProUGUI _champ;
    [SerializeField][Tooltip("Délai avec lequel le texte monte")] float _delaiPourMonter;
    public float DelaiPourMonter => _delaiPourMonter;
    [SerializeField][Tooltip("Décalage avec le lequel le texte va monter en fonction du délai")] float _decalagePourMonter;
    public float DecalagePourMonter => _decalagePourMonter;
    /// <summary>
    /// Fonction publique servant à changer le texte du champ.
    /// </summary>
    /// <param name="texte"></param>
    public void ChangerTexte(string texte)
    {
        _champ.text = texte;
    }
    /// <summary>
    /// Fonction publique servant à détruire l'objet.
    /// </summary>
    public void Detruire()
    {
        Destroy(gameObject);
    }
}
