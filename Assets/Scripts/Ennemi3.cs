using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Ennemi3 : ObjetInteractif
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

    Vector2 _direction = Vector2.left;

    [Header("Détection")]
    [SerializeField][Tooltip("LayerMask servant à détecter le joueur")] LayerMask _layerMaskJoueur;
    [SerializeField][Tooltip("Distance maximale de détection du joueur")] float _distanceVision = 2f;
    [SerializeField][Tooltip("LayerMask servant à détecter les murs et le terrain")] LayerMask _layerMaskTerrain;
    [SerializeField][Tooltip("Distance de vérification des murs devant l'ennemi")] float _distanceTerrain = 0.5f;

    [Header("Combat")]
    [SerializeField][Tooltip("Dégâts de base infligés au joueur lors d'une collision")] float _degatBase = 10f;
    [SerializeField][Tooltip("Dégâts ajoutés par niveau")] float _degatParNiveau = 5f;
    [SerializeField][Tooltip("Prefab du projectile à tirer pendant l'attaque")] GameObject _prefabProjectile;
    [SerializeField][Tooltip("Délai entre chaque tir")] float _delaiTir = 2f;
    [SerializeField][Tooltip("Délai entre chaque tir")] GameObject _emboutCanon;
    [SerializeField][Tooltip("Délai entre chaque tir")] GameObject _pivotCanon;

    [Header("Effets visuels")]
    [SerializeField][Tooltip("Sprite affiché lorsque l'ennemi est mort")] Sprite _spriteMort;
    [SerializeField][Tooltip("Prefab de particules instancié lors de la mort de l'ennemi")] GameObject _particulesMort;

    [Header("Effets sonores")]
    [SerializeField][Tooltip("Effet sonore joué lors du saut d'attaque")] AudioClip _sonTir;
    [SerializeField][Tooltip("Effet sonore joué lors de la mort de l'ennemi")] AudioClip _sonMort;

    [Header("Délai de destruction")]
    [SerializeField][Tooltip("Temps avant la destruction complète de l'ennemi après sa mort")] float _delaiMort = 1.5f;

    bool _estEnAttaque = false;
    bool _attaqueCommence = false;
    bool _aFaitHit = false;
    Vector2 _directionJoueur = new();
    float _angleVersJoueur = 0;
    GameObject _player;

    void Start()
    {
        // _anim = GetComponent<Animator>();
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
        if (collision.gameObject.tag == "Player")
        {
            _player = collision.gameObject;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _player = null;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Perso>().ToucherGoutte(
                Mathf.Clamp(
                    _degatBase + (_degatParNiveau * _donnees.NumeroNiveau),
                    0f,
                    30f
                )
            );
        }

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
            transform.rotation = Quaternion.identity;
            VerifierPresenceJoueur();
            if (_estEnAttaque) OrienterCanon();
            if (!_estEnAttaque) VerifierMur();
            if (_estEnAttaque)
            {
                _rb.linearVelocity = Vector2.zero;
                if (!_attaqueCommence) StartCoroutine(Tirer());
            }
            else
            {
                Bouger();
            }
            OrienterSprite();
        }
    }

    void VerifierPresenceJoueur()
    {
        if (_player != null && Vector3.Distance(_player.transform.position, transform.position) <= _distanceVision)
        {
            _estEnAttaque = true;
        }
        else
        {
            _estEnAttaque = false;
        }
    }

    void VerifierMur()
    {
        RaycastHit2D hitSol = Physics2D.Raycast(transform.position, _direction + Vector2.up, _distanceTerrain, _layerMaskTerrain);
        if (!hitSol) ChangerDirection();
        RaycastHit2D hitMur = Physics2D.Raycast(transform.position, _direction, _distanceTerrain, _layerMaskTerrain);
        if (hitMur) ChangerDirection();
    }

    IEnumerator Tirer()
    {
        _attaqueCommence = true;
        _rb.linearVelocity = Vector2.zero;
        while (_estEnAttaque)
        {
            // OrienterCanon();
            GameObject projectile = Instantiate(_prefabProjectile, _emboutCanon.transform.position, Quaternion.identity);
            projectile.GetComponent<ProjectileFlamme>().Direction = _directionJoueur;
            // _anim.SetBool("aFiniAttaque", false);
            // _estEnAttaque = true;
            if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonTir);
            yield return new WaitForSeconds(_delaiTir);
        }
        _attaqueCommence = false;
    }

    void OrienterCanon()
    {
        _directionJoueur = (_player.transform.position - _emboutCanon.transform.position).normalized;
        _angleVersJoueur = Mathf.Atan2(_directionJoueur.y, _directionJoueur.x) * Mathf.Rad2Deg + 90f;
        Quaternion rotationTir = Quaternion.Euler(0, 0, _angleVersJoueur);
        _pivotCanon.transform.rotation = rotationTir;
    }

    void Bouger()
    {
        // _anim.SetBool("estEnBonk", false);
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

        // Destroy(_anim);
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
