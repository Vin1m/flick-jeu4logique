using System.Collections;
using UnityEngine;
/// <summary>
/// Classe gérant un piège qui génère des gouttes de façon répétée.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Piege : MonoBehaviour
{
    [SerializeField][Tooltip("Délai entre chaque goutte instanciée")] float _delaiGoutte = 2.5f; // Champ sérialisé du délai entre chaque instanciation de goutte
    [SerializeField][Tooltip("Prefab de la goutte à instancier")] GameObject _prefabGoutte; // Champ sérialisé du prefab de goutte (à instancier)
    [SerializeField][Tooltip("Décalage par rapport au piège avec lequel la goutte sera instanciée")] Vector3 _decalageGoutte; // Champ sérialisé du décalage de la goutte à son instanciation par rapport à l'objet parent (le piège)
    [SerializeField][Tooltip("Décalage en x des trous adjacents au trou central si le cas se présente")] float _decalageX = 0f; //#synthese
    [SerializeField][Tooltip("Volume du son de la goutte")] float _volumeSon = 1f; //#synthese
    [SerializeField][Tooltip("Son joué lorsque la goutte tombe du tuyau")] AudioClip _sonGoutte; //#synthese
    AudioSource _audio;

    void Start()
    {
        float delaiGoutteInit = _delaiGoutte; //#synthese
        _delaiGoutte = delaiGoutteInit + Random.Range(-0.5f, 1f); //#synthese
        _audio = GetComponent<AudioSource>();
        // Début de la coroutine InstancierGoutte avec le prefab de la goutte et le délaiGoutte
        StartCoroutine(InstancierGoutte(_prefabGoutte, _delaiGoutte,0));
        if (_decalageX != 0f) //#synthese
        {
            _delaiGoutte = delaiGoutteInit + Random.Range(-0.5f, 1f);
            StartCoroutine(InstancierGoutte(_prefabGoutte, _delaiGoutte, _decalageX));
            _delaiGoutte = delaiGoutteInit + Random.Range(-0.5f, 1f);
            StartCoroutine(InstancierGoutte(_prefabGoutte, _delaiGoutte, -_decalageX));
        }

    }

    /// <summary>
    /// Coroutine qui instancie des prefabs (de goutte) avec un délai à l'infini
    /// </summary>
    /// <param name="goutte">Le prefab de la goutte qui sera instancié</param>
    /// <param name="delai">Le délai avec lequel le prefab sera instancié entre chaque instanciation</param>
    IEnumerator InstancierGoutte(GameObject goutte, float delai, float decalageEnX)
    {
        Vector3 decalage = (decalageEnX == 0) ? new(0, 0, 0) : new(decalageEnX, 0, 0); //#synthese
        while (true)
        {
            //Instancie la goutte sur l'objet parent avec le decalage
            if (_audio != null) //#synthese
            {
                _audio.pitch = Random.Range(0.8f, 1.2f);
                _audio.PlayOneShot(_sonGoutte, _volumeSon);
            }
            Instantiate(goutte, transform.position - _decalageGoutte + decalage, Quaternion.identity, transform);
            //Attend le délai et recommence la boucle While
            yield return new WaitForSeconds(delai);
        }
    }
}
