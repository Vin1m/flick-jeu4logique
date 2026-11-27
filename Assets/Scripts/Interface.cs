using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Classe qui permet de gérer l'interface grâce à des UnityEvents
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Interface : MonoBehaviour
{
    [SerializeField][Tooltip("Texte du numéro du niveau")] TextMeshProUGUI _texteNiveau;
    [SerializeField][Tooltip("Texte du temps restant du niveau")] TextMeshProUGUI _texteTemps;
    [SerializeField][Tooltip("Texte du score du niveau")] TextMeshProUGUI _texteScore;
    [SerializeField][Tooltip("Données du niveau")] SONiveau _donnees;


    [SerializeField][Tooltip("Canvas de la première chandelle du chandelier")] Canvas _canvasChandelier1;
    [SerializeField][Tooltip("Canvas de la deuxième chandelle du chandelier")] Canvas _canvasChandelier2;


    [SerializeField][Tooltip("Image du double saut dans l'interface")] Image _refDoubleSautUI;
    [SerializeField][Tooltip("Sprite du double saut actif")] Sprite _sprDoubleSautActif;
    Sprite _sprDoubleSautInactif;
    [SerializeField][Tooltip("Image de la clé dans l'interface")] Image _refCleUI;
    [SerializeField][Tooltip("Sprite de la clé active")] Sprite _sprCleActif;
    Sprite _sprCleInactif;

    UnityEvent _miseAJourTemps = new UnityEvent();
    public UnityEvent MiseAJourTemps => _miseAJourTemps;

    UnityEvent _miseAJourNumNiveau = new UnityEvent();
    public UnityEvent MiseAJourNumNiveau => _miseAJourNumNiveau;

    UnityEvent _miseAJourScore = new UnityEvent();
    public UnityEvent MiseAJourScore => _miseAJourScore;

    void Awake()
    {
        _sprDoubleSautInactif = _refDoubleSautUI.sprite;
        _sprCleInactif = _refCleUI.sprite;
        DesactiverChandelierUI();
    }
    /// <summary>
    /// Fonction qui change le numéro du niveau dans l'interface.
    /// </summary>
    public void ChangerTexteNiveau()
    {
        if (_texteNiveau != null) _texteNiveau.text = $"Niveau : {_donnees.NumeroNiveau}";
    }
    /// <summary>
    /// Fonction qui change le temps restant dans l'interface.
    /// </summary>
    public void ChangerTexteTemps()
    {
        _texteTemps.text = $"Temps : {_donnees.TempsRestant}";
    }
    /// <summary>
    /// Fonction qui change le score dans l'interface.
    /// </summary>
    public void ChangerTexteScore()
    {
        _texteScore.text = $"{_donnees.Score}";
    }
    /// <summary>
    /// Fonction qui active l'image du double saut dans l'interface.
    /// </summary>
    public void ChangerImageDoubleSaut()
    {
        _refDoubleSautUI.sprite = _sprDoubleSautActif;
    }
    /// <summary>
    /// Fonction qui active l'image de la clé dans l'interface.
    /// </summary>
    public void ChangerImageCle()
    {
        _refCleUI.sprite = _sprCleActif;
    }
    /// <summary>
    /// Fonction qui active l'interface du chandelier dans l'interface.
    /// </summary>
    public void ActiverChandelierUI()
    {
        if (_canvasChandelier1 != null && _canvasChandelier2 != null)
        {
            _canvasChandelier1.enabled = true;
            _canvasChandelier2.enabled = true;
        }
    }
    /// <summary>
    /// Fonction qui désactive l'interface du chandelier dans l'interface.
    /// </summary>
    public void DesactiverChandelierUI()
    {
        if (_canvasChandelier1 != null && _canvasChandelier2 != null)
        {
            _canvasChandelier1.enabled = false;
            _canvasChandelier2.enabled = false;
        }
    }
    /// <summary>
    /// Fonction qui réinitialise les images dans l'interface.
    /// </summary>
    public void ReinitialiserImagesUI()
    {
        _refDoubleSautUI.sprite = _sprDoubleSautInactif;
        _refCleUI.sprite = _sprCleInactif;
        DesactiverChandelierUI();
    }
}
