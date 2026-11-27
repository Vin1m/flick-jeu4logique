using TMPro;
using UnityEngine;
/// <summary>
/// Classe qui gère en entier la scène PointsBonus.
/// S'occupe d'octroyer les points bonus au score du joueur, et affiche tous les nombres nécessaires sur la scène.
/// S'occupe également de réinitialiser le nombre de chandelles du niveau entre les niveaux.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class PointsBonus : MonoBehaviour
{
    [Header("Données")]
    [SerializeField][Tooltip("Données du jeu (niveau et personnage)")] SONiveau _donnees;

    [Header("Multiplicateurs")]
    [SerializeField][Tooltip("Multiplicateur de points pour le temps restant")] int _multTemps = 10;
    [SerializeField][Tooltip("Multiplicateur de points pour les chandelles restantes")] int _multChandelles = 100;

    [Header("Champs de texte")]
    [SerializeField][Tooltip("Champ de texte pour le temps restant + son multiplicateur")] TextMeshProUGUI _texteTemps;
    [SerializeField][Tooltip("Champ de texte pour le score total du temps restant")] TextMeshProUGUI _texteScoreTemps;
    [SerializeField][Tooltip("Champ de texte pour les chandelles restantes")] TextMeshProUGUI _texteChandellesRestantes;
    [SerializeField][Tooltip("Champ de texte pour score total des chandelless restantes + son multiplicateur")] TextMeshProUGUI _texteScoreChandelles;
    [SerializeField][Tooltip("Champ de texte pour le total de points des bonus")] TextMeshProUGUI _texteScoreBonus;
    [SerializeField][Tooltip("Champ de texte pour le score avant les bonus + le score des bonus")] TextMeshProUGUI _texteAdditionScoreTotal;
    [SerializeField][Tooltip("Champ de texte pour le total des points du score + les bonus")] TextMeshProUGUI _texteScoreTotal;

    int _scoreBonus = 0;

    void Awake()
    {
        AfficherScoreTemps();
        AfficherScoreChandelles();
        AfficherScoreBonus();
        AfficherScoreTotal();
        _donnees.ReinitialiserNbChandelles();
    }
    /// <summary>
    /// Fonction permettant d'afficher les points pour le temps restant dans les bons champs de textes.
    /// </summary>
    void AfficherScoreTemps()
    {
        _texteTemps.text = _donnees.TempsRestant + "s x " + _multTemps;
        _texteScoreTemps.text = _donnees.CalculerScoreTemps(_multTemps) + "";
    }
    /// <summary>
    /// Fonction permettant d'afficher les points pour les chandelles restantes dans les bons champs de textes.
    /// </summary>
    void AfficherScoreChandelles()
    {
        _texteChandellesRestantes.text = _donnees.NbChandelles + " x " + _multChandelles;
        _texteScoreChandelles.text = _donnees.CalculerScoreChandelles(_multChandelles) + "";
    }
    /// <summary>
    /// Fonction permettant d'afficher les points bonus totaux dans le bon champ de texte.
    /// </summary>
    void AfficherScoreBonus()
    {
        _scoreBonus = _donnees.CalculerScoreTemps(_multTemps) + _donnees.CalculerScoreChandelles(_multChandelles);
        _texteScoreBonus.text = _scoreBonus + "";
    }
    /// <summary>
    /// Fonction permettant d'afficher le score total du joueur et les points bonus additionnés dans les bons champs de textes;
    /// </summary>
    void AfficherScoreTotal()
    {
        _texteAdditionScoreTotal.text = _donnees.Score + " + " + _scoreBonus;
        _texteScoreTotal.text = _donnees.CalculerScoreFinal(_multTemps, _multChandelles) + "";
    }
}
