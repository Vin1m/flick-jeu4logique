using UnityEngine;
/// <summary>
/// Classe qui permet de gérer une piste musicale à elle seule.
/// Contient plusieurs fonctions permettant de se contrôler elle-même.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class PisteMusicale : MonoBehaviour
{
    [SerializeField][Tooltip("Type de la piste musicale, servant à la différencier des autres dans les scripts")] TypeMusique _type;
    public TypeMusique Type => _type;
    [SerializeField][Tooltip("Temps en secondes pour faire le fondu")] float _tempsFondu = 4f;
    public float TempsFondu => _tempsFondu;

    AudioSource _source;
    public AudioSource Source => _source;

    void Awake()
    {
        _source = GetComponent<AudioSource>();
        _source.loop = true;
    }
    /// <summary>
    /// Fonction publique permettant de joueur une musique avec un "fade-in" sur la piste musicale
    /// </summary>
    public void JouerMusique()
    {
        _source.Play();
        _source.volume = 0;
        StartCoroutine(GestAudio.Instance.CoroutineFaireFondu(this, TempsFondu, GestAudio.Instance.VolumeMax));
    }
    /// <summary>
    /// Fonction permettant d'arrêter complèrement la musique de la piste musicale en arrêtant tout fondu de volume si un était en cours.
    /// </summary>
    public void ArreterMusique()
    {
        StopAllCoroutines();
        GestAudio.Instance.StopAllCoroutines();
        _source.Stop();
    }
    /// <summary>
    /// Fonction permettant de silencer la piste musicale en arrêtant tout fondu de volume si un était en cours.
    /// </summary>
    public void SilencerMusique()
    {
        StopAllCoroutines();
        GestAudio.Instance.StopAllCoroutines();
        _source.volume = 0;
    }
    /// <summary>
    /// Fonction permettrant de faire un fondu à zéro sur le volume de la piste musicale.
    /// </summary>
    public void FonduAZeroMusique()
    {
        StartCoroutine(GestAudio.Instance.CoroutineFaireFondu(this, TempsFondu, 0f));
    }
}
