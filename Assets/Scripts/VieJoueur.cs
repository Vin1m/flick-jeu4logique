using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// <summary>
/// Classe qui contrôle la vie du joueur ainsi que la vie du chandelier dans l'interface.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class VieJoueur : MonoBehaviour
{
    [SerializeField][Tooltip("Image de la vie restante du personnage dans l'interface")] Image _imgVieRestante;
    [SerializeField][Tooltip("Image de la vie restante de la première chandelle du chandelier dans l'interface")] Image _imgVieChandelier1;
    [SerializeField][Tooltip("Image de la vie restante de la deuxième chandelle du chandelier dans l'interface")] Image _imgVieChandelier2;
    Perso _perso;

    UnityEvent _miseAJourVieJoueur = new UnityEvent();
    public UnityEvent MiseAJourVieJoueur => _miseAJourVieJoueur;

    UnityEvent _miseAJourVieChandelier = new UnityEvent();
    public UnityEvent MiseAJourVieChandelier => _miseAJourVieChandelier;

    void Awake()
    {
        _perso = GetComponent<Perso>();
        ReinitialiserBarreVie();
        ReinitialiserBarreVieChandelier();
    }
    /// <summary>
    /// Fonction publique servant à réduire la vie du joueur dans l'interface.
    /// </summary>
    public void ReduireVieJoueur()
    {
        float ratioVie = Mathf.Clamp(_perso.VieRestante/_perso.VieTotal,0f,1f);
        _imgVieRestante.fillAmount = ratioVie;
    }
    /// <summary>
    /// Fonction réinitialisant la barre de vie principale dans l'interface.
    /// </summary>
    void ReinitialiserBarreVie()
    {
        _imgVieRestante.fillAmount = 1f;
    }
    /// <summary>
    /// Fonction publique servant à réduire la vie de chandelier dans l'interface.
    /// S'occupe de distribuer également la vie du chandelier entre deux chandelles.
    /// </summary>
    public void ReduireVieChandelier()
    {
        float vieChandelleTotal = _perso.VieChandelierTotal/2;
        float ratioVie1 = Mathf.Clamp((_perso.VieChandelierRestante-vieChandelleTotal)/vieChandelleTotal,0f,1f);
        float ratioVie2 = Mathf.Clamp(_perso.VieChandelierRestante/vieChandelleTotal,0f,1f);
        if (_perso.VieChandelierRestante >= vieChandelleTotal) _imgVieChandelier1.fillAmount = ratioVie1;
        else if (_perso.VieChandelierRestante < vieChandelleTotal)
        {
            _imgVieChandelier1.fillAmount = 0;
            _imgVieChandelier2.fillAmount = ratioVie2;  
        }
    }
    /// <summary>
    /// Fonction réinitialisant la barre de vie des chandelles du chandelier dans l'interface.
    /// </summary>
    void ReinitialiserBarreVieChandelier()
    {
        _imgVieChandelier1.fillAmount = 1f;
        _imgVieChandelier2.fillAmount = 1f;
    }
}
