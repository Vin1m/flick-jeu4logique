using System.Collections;
using UnityEngine;
/// <summary>
/// Classe qui contrôle le déclenchement des musiques à travers plusieurs pistes musicales avec des fondus.
/// Contrôle aussi le volume des pistes et fournit une fonction pour faire jouer des sons.
/// Possède un Singleton et DontDestroyOnLoad pour permettre à son objet de se déplacer de scène en scène.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class GestAudio : MonoBehaviour
{
    [SerializeField][Range(0,1)][Tooltip("Volume auquel les musiques joueront")] float _volumeMax = 1f;
    public float VolumeMax => _volumeMax;

    PisteMusicale[] _tpistes;
    public PisteMusicale[] TPistes => _tpistes;

    AudioSource _audio;

    static GestAudio _instance;
    static public GestAudio Instance => _instance;


    void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        _audio = GetComponent<AudioSource>();
        _tpistes = GetComponentsInChildren<PisteMusicale>();

    }

    /// <summary>
    /// Coroutine permettant d'interpoler (avec Lerp) le volume d'une piste de son volume actuel jusqu'au volumeFinal.
    /// </summary>
    /// <param name="piste">Piste qui vera son volume interpolé</param>
    /// <param name="temps">Temps avec lequel le volume sera interpolé</param>
    /// <param name="volumeFinal">Volume final que doit atteindre la piste à la fin de l'interpolation</param>
    /// <returns></returns>
    public IEnumerator CoroutineFaireFondu(PisteMusicale piste, float temps, float volumeFinal)
    {
        AudioSource source = piste.GetComponent<AudioSource>();
        float volumeInit = source.volume;
        float tempsEcoule = 0f;
        while (tempsEcoule < temps)
        {
            tempsEcoule += Time.deltaTime;
            source.volume = Mathf.Lerp(volumeInit, volumeFinal, tempsEcoule / temps);
            yield return null;
        }
        source.volume = volumeFinal;
    }

    /// <summary>
    /// Courte fonction publique permettant de jouer une seule fois un AudioClip qu'on lui fournit.
    /// </summary>
    /// <param name="clip">Clip à faire jouer</param>
    public void JouerSon(AudioClip clip, float pitch = 1f)
    {
        _audio.pitch = pitch;
        _audio.PlayOneShot(clip,1);
    }
}
