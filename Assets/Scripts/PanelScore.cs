using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Classe qui fournit les éléments d'un panel pour pouvoir les afficher et les contrôler à l'extérieur.
/// Fournit également une fonction qui appelle l'enregistrement dans le TableauDHonneur.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class PanelScore : MonoBehaviour
{
    [SerializeField][Tooltip("InputField servant à afficher le nom du joueur")] TMP_InputField _inputNom;
    public TMP_InputField InputNom  => _inputNom;
    [SerializeField][Tooltip("Champ de texte servant à afficher le score")] TextMeshProUGUI _texteScore;
    public TextMeshProUGUI TexteScore => _texteScore;
    [SerializeField][Tooltip("Bouton servant à enregistrer les données du joueur")] Button _boutonEnregister;
    public Button BoutonEnregistrer => _boutonEnregister;
    /// <summary>
    /// Fonction permettant d'enregistrer les données du joueur dans le TableauDHonneur (son parent)
    /// </summary>
    public void Enregistrer()
    {
        GetComponentInParent<TableauDHonneur>().Enregistrer();
    }
}
