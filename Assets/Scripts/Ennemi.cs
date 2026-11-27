using System.Collections;
using UnityEngine;

/// <summary>
/// Classe contrôlant le comportement général de l'ennemi.
/// Gère ses déplacements, ses attaques, ses collisions et sa destruction.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Ennemi : ObjetInteractif
{
    [Header("Références générales")]
    [SerializeField][Tooltip("Données du niveau contenant le score et le numéro du niveau")] SONiveau _donnees;
    [SerializeField][Tooltip("Lien sérialisé avec le niveau tutoriel lorsqu'aucun niveau standard n'est chargé")] NiveauTutoriel _niveauTuto;

    Rigidbody2D _rb;
    SpriteRenderer _sr;
    Animator _anim;

    Coroutine _coroutineDeplacement;

    [Header("Déplacements")]
    [SerializeField][Tooltip("Vitesse horizontale de déplacement de l'ennemi")] float _vitesse = 1f;
    [SerializeField][Tooltip("Force verticale appliquée lors du saut d'attaque")] float _forceSautY = 10f;
    [SerializeField][Tooltip("Force horizontale appliquée lors du saut d'attaque")] float _forceSautX = 1f;

    Vector2 _direction = Vector2.left;

    [Header("Détection")]
    [SerializeField][Tooltip("LayerMask servant à détecter le joueur")] LayerMask _layerMaskJoueur;
    [SerializeField][Tooltip("Distance maximale de détection du joueur")] float _distanceVision = 2f;
    [SerializeField][Tooltip("LayerMask servant à détecter les murs et le terrain")] LayerMask _layerMaskTerrain;
    [SerializeField][Tooltip("Distance de vérification des murs devant l'ennemi")] float _distanceTerrain = 0.5f;

    [Header("Combat")]
    [SerializeField][Tooltip("Dégâts de base infligés au joueur lors d'une collision")] float _degatBase = 10f;
    [SerializeField][Tooltip("Dégâts ajoutés par niveau")] float _degatParNiveau = 5f;

    [Header("Rebond")]
    [SerializeField][Tooltip("Temps d'arrêt lors du rebond")] float _delaiArretBonk = 0.3f;
    [SerializeField][Tooltip("Temps avant de pouvoir rebondir à nouveau")] float _delaiRebonk = 1f;
    [SerializeField][Tooltip("Force horizontale du rebond")] float _forceBonkX = 1.2f;
    [SerializeField][Tooltip("Force verticale du rebond")] float _forceBonkY = 5f;

    [Header("Attaque")]
    [SerializeField][Tooltip("Délai avant reprise du mouvement après attaque")] float _delaiRedeplacerAttaque = 2f;

    [Header("Effets visuels")]
    [SerializeField][Tooltip("Sprite affiché lorsque l'ennemi est mort")] Sprite _spriteMort;
    [SerializeField][Tooltip("Prefab de particules instancié lors de la mort de l'ennemi")] GameObject _particulesMort;

    [Header("Effets sonores")]
    [SerializeField][Tooltip("Effet sonore joué lors du saut d'attaque")] AudioClip _sonSaut;
    [SerializeField][Tooltip("Effet sonore joué lorsque l'ennemi frappe un mur")] AudioClip _sonBonk;
    [SerializeField][Tooltip("Effet sonore joué lors de la mort de l'ennemi")] AudioClip _sonMort;

    [Header("Délai de destruction")]
    [SerializeField][Tooltip("Temps avant la destruction complète de l'ennemi après sa mort")] float _delaiMort = 1.5f;

    bool _estEnAttaque = false;
    bool _peutFaireDegat = true;
    bool _aFaitHit = false;
    bool _estEnBonk = false;

    void Start()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();

        if (Niveau.Instance != null)
            Niveau.Instance._interface.MiseAJourScore.AddListener(Niveau.Instance._interface.ChangerTexteScore);
        else
            _niveauTuto._interface.MiseAJourScore.AddListener(_niveauTuto._interface.ChangerTexteScore);

        _coroutineDeplacement = StartCoroutine(CoroutineDeplacement());
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("TuilesBloc") && !_estEnBonk)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, _direction, _distanceTerrain - 0.1f, _layerMaskTerrain);
            if (hit)
            {
                _estEnBonk = true;
                _anim.SetBool("estEnBonk", _estEnBonk);
                StartCoroutine(CoroutineBonk(_delaiArretBonk, _delaiRebonk));
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player" && _peutFaireDegat)
        {
            _peutFaireDegat = false;
            _estEnBonk = true;
            _anim.SetBool("estEnBonk", _estEnBonk);

            StartCoroutine(CoroutineBonk(_delaiArretBonk, _delaiRebonk));

            collision.gameObject.GetComponent<Perso>().ToucherGoutte(
                Mathf.Clamp(
                    _degatBase + (_degatParNiveau * _donnees.NumeroNiveau),
                    0f,
                    30f
                )
            );
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            collision.gameObject.GetComponent<ProjectileFlamme>().Detruire();
            StopAllCoroutines();
            StartCoroutine(CoroutineDetruire(_delaiMort));
        }
    }

    IEnumerator CoroutineDeplacement()
    {
        while (true)
        {
            yield return new WaitForFixedUpdate();
            VerifierPresenceJoueur();
            VerifierMur();
            if (!_estEnAttaque) Bouger();
            OrienterSprite();
        }
    }

    void VerifierPresenceJoueur()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, _direction, _distanceVision, _layerMaskJoueur);
        if (hit && !_aFaitHit)
        {
            _anim.SetTrigger("saute");
            _aFaitHit = true;
            StopCoroutine(_coroutineDeplacement);
            StartCoroutine(CoroutineAttaquer(_delaiRedeplacerAttaque));
        }
    }

    void VerifierMur()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, _direction, _distanceTerrain, _layerMaskTerrain);
        if (hit) ChangerDirection();
    }

    IEnumerator CoroutineAttaquer(float delaiRedeplacer)
    {
        _anim.SetBool("aFiniAttaque", false);
        _estEnAttaque = true;
        _rb.linearVelocity = Vector2.zero;

        Vector2 vecteur = new(_direction.x * _vitesse * _forceSautX, _forceSautY);
        _rb.AddForce(vecteur, ForceMode2D.Impulse);

        if (GestAudio.Instance != null)
            GestAudio.Instance.JouerSon(_sonSaut);

        yield return new WaitForSeconds(delaiRedeplacer);

        _estEnAttaque = false;
        transform.rotation = Quaternion.identity;
        _anim.SetBool("aFiniAttaque", true);

        _coroutineDeplacement = StartCoroutine(CoroutineDeplacement());
    }

    void Bouger()
    {
        _anim.SetBool("estEnBonk", false);
        _aFaitHit = false;
        transform.rotation = Quaternion.identity;

        _rb.linearVelocity = new Vector2(_direction.x * _vitesse, _rb.linearVelocityY);
    }

    void ChangerDirection()
    {
        _direction = (_direction == Vector2.left) ? Vector2.right : Vector2.left;
    }

    void OrienterSprite()
    {
        if (_rb.linearVelocityX < 0) _sr.flipX = true;
        if (_rb.linearVelocityX > 0) _sr.flipX = false;
    }

    IEnumerator CoroutineBonk(float delaiArret, float delaiRebonk)
    {
        if (GestAudio.Instance != null)
            GestAudio.Instance.JouerSon(_sonBonk);

        _rb.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;

        _rb.AddForce(new(_forceBonkX * -_direction.x, _forceBonkY), ForceMode2D.Impulse);

        yield return new WaitForSeconds(delaiArret);

        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0f;

        yield return new WaitForSeconds(delaiRebonk);

        OrienterSprite();
        _estEnBonk = false;
        _peutFaireDegat = true;
    }

    IEnumerator CoroutineDetruire(float delaiMort)
    {
        _donnees.Score += _pointsObjet;
        AfficherTexteAnime("+ " + _pointsObjet);

        if (Niveau.Instance != null)
            Niveau.Instance._interface.MiseAJourScore.Invoke();
        else
            _niveauTuto._interface.MiseAJourScore.Invoke();

        if (GestAudio.Instance != null)
            GestAudio.Instance.JouerSon(_sonMort);

        Destroy(_anim);
        transform.rotation = Quaternion.identity;
        _sr.sprite = _spriteMort;
        _rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;
        Destroy(_rb);

        Instantiate(_particulesMort, transform.position, Quaternion.identity);

        yield return new WaitForSeconds(delaiMort);

        Destroy(gameObject);
    }
}