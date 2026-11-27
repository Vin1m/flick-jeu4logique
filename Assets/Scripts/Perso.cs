using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
/// <summary>
/// Classe qui controle les déplacements du personnage, du saut et du double saut avec animations.
/// Contrôle également les intéractions avec les différents objets.
/// Contrôle également la vie du personnage et du chandelier.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Perso : DetecteurSol {
    [Header("Références générales")]
    [SerializeField][Tooltip("Données principales du niveau contenant le score, le numéro du niveau et divers paramètres de jeu")] SONiveau _donnees; //#tp3
    [SerializeField][Tooltip("Rigidbody2D utilisé pour gérer les déplacements physiques du personnage")] Rigidbody2D _rb;
    [SerializeField][Tooltip("Caméra Cinemachine suivant le personnage durant le niveau")] CinemachineCamera _camera; //#synthese
    [SerializeField][Tooltip("Lumière 2D attachée au personnage")] Light2D _lumierePerso; //#synthese
    [SerializeField][Tooltip("Lien sérialisé avec le niveau tutoriel lorsqu'aucun niveau standard n'est chargé")] public NiveauTutoriel _niveauTuto; //#tp3
    [SerializeField][Tooltip("Objet représentant la flamme du personnage au-dessus de sa tête")] GameObject _flammePerso; //#synthese
    float _intensiteBase; //#synthese
    SpriteRenderer _sr;
    Niveau _niveau; //#tp3
    VieJoueur _vieJoueur;
    Animator _anim; //#tp4

    [Header("Déplacements et saut")]
    [SerializeField][Tooltip("Vitesse horizontale de déplacement du personnage")] float _vitesse = 5f;
    [SerializeField][Tooltip("Force verticale appliquée lors du saut")] float _forceSaut = 10f;
    [SerializeField][Tooltip("Nombre maximal de frames durant lesquelles le saut conserve une poussée verticale")] int _nbFramesMax = 10;
    [SerializeField][Tooltip("Détermine si le personnage possède la capacité de double saut")] bool _aDoubleSaut = true;
    float _axeHorizontal;
    int _nbFramesRestant = 0;
    bool _veutSauter = false;
    bool _peutDoubleSaut = false;
    bool _aFiniSaut = false;
    bool _aFaitSonSaut = false; //#tp4
    bool _aFaitSonChute = false; //#tp4
    bool _regardeADroite; //#synthese

    [Header("Propulsion")]
    [SerializeField][Tooltip("Force appliquée lors de la propulsion horizontale")] float _forcePropulsion = 7f; //#synthese
    [SerializeField][Tooltip("Temps d'attente avant de pouvoir effectuer une nouvelle propulsion")] float _delaiPropulsion = 2f; //#synthese
    [SerializeField][Tooltip("Durée de la pause avant de remettre le personnage en dash")] float _dureePausePropulsion = 0.4f; //#synthese
    bool _aPropulsion = false; //#synthese
    bool _peutPropulser = true; //#synthese
    bool _estEnPropulsion = false; //#synthese

    [Header("Attaque")]
    [SerializeField][Tooltip("Prefab de la flamme projetée lors d'une attaque")] GameObject _prefabFlamme; //#synthese
    [SerializeField][Tooltip("Temps d'attente avant de pouvoir réattaquer")] float _delaiAttaque = 0.3f; //#synthese
    [SerializeField][Tooltip("Quantité de vie consommée à chaque attaque")] float _coutDeVieAttaque = 5; //#synthese
    bool _peutAttaquer = true; //#synthese

    [Header("Vie du personnage")]
    [SerializeField][Tooltip("Vie maximale du personnage")] float _vieTotal = 100; //#tp3
    public float VieTotal => Mathf.Clamp(_vieTotal, 0, 100);
    float _vieRestante = 0; //#tp3
    public float VieRestante //#tp3
    {
        get { return _vieRestante; } //#synthese
        set { _vieRestante = Mathf.Clamp(value, 0, 100); } //#synthese
    }
    [SerializeField][Tooltip("Taux de baisse de vie dans le niveau tutoriel")] float _tauxBaisseVieTutoriel = 0.2f; //#synthese
    [SerializeField][Tooltip("Taux auquel la vie du personnage diminue progressivement avec le temps")] float _tauxBaisseVie = 0.01f; //#tp3
    [SerializeField][Range(0.1f, 1f)][Tooltip("Fraction de vie restante à partir de laquelle la musique de danger se déclenche")] float _tauxVieBasse = 0.4f; //#tp4
    [SerializeField][Tooltip("Réduction du taux de baisse de vie par niveau")] float _tauxReduitParNiveau = 0.003f; //#synthese
    [SerializeField][Tooltip("Valeur minimale du taux de baisse de vie (clamp)")] float _tauxBaisseVieMin = 0.01f; //#synthese
    [SerializeField][Tooltip("Valeur maximale du taux de baisse de vie (clamp)")] float _tauxBaisseVieMax = 0.02f; //#synthese
    [SerializeField][Tooltip("Baisse de vie par tick dans la coroutine CoroutineBaisserVie")] float _baisseVieParTick = 0.1f; //#synthese

    [Header("Vie du chandelier")]
    [SerializeField][Tooltip("Vie maximale du chandelier protégeant le personnage")] float _vieChandelierTotal = 50; //#tp3
    public float VieChandelierTotal => _vieChandelierTotal; //#tp3
    float _vieChandelierRestante = 0;
    public float VieChandelierRestante => _vieChandelierRestante; //#tp3
    [SerializeField][Tooltip("Détermine si le personnage possède actuellement le chandelier")] bool _aChandelier = false; //#tp3
    [SerializeField][Tooltip("Baisse de vie du chandelier par tick dans CoroutineBaisserVieChandelier")] float _baisseVieChandelierParTick = 0.1f; //#synthese

    [Header("Particules et effets visuels")]
    [SerializeField][Tooltip("Délai entre chaque changement de couleur lors d'un coup reçu")] float _delaiChangementCouleur = 0.2f; //#synthese
    [SerializeField][Tooltip("Système de particules joué lorsque le personnage se déplace")] ParticleSystem _particulesPerso; //#tp3
    [SerializeField][Tooltip("Seuil de mouvement horizontal minimal pour jouer les particules")] float _seuilMouvementParticules = 0.01f; //#synthese
    [SerializeField][Tooltip("Couleur appliquée aux particules lorsque le chandelier est obtenu")] Color _couleurParticulesChandelier;
    [SerializeField][Tooltip("Sprite utilisé par les particules après l'obtention du double saut")] Sprite _sprParticulesDoubleSaut;
    [SerializeField][Tooltip("Couleur de début de particules du double saut")] Color _couleurPartDoubleSaut; //#synthese

    [Header("Effets sonores")]
    [SerializeField][Tooltip("Effet sonore joué lors du saut du personnage")] AudioClip _sonSaut; //#tp4
    [SerializeField][Tooltip("Effet sonore joué lorsque le personnage retouche le sol")] AudioClip _sonChute; //#tp4
    [SerializeField][Tooltip("Effet sonore joué lorsque le personnage subit des dégâts")] AudioClip _sonDegats; //#synthese
    [SerializeField][Tooltip("Effet sonore joué lorsqu'une chandelle est récupérée")] AudioClip _sonChandelle; //#synthese
    [SerializeField][Tooltip("Effet sonore joué lors d'une attaque")] AudioClip _sonAttaque; //#synthese

    [Header("Lumière du personnage")]
    [SerializeField][Tooltip("Variation aléatoire de l'intensité lumineuse par frame")] float _variationLumiere = 0.03f; //#synthese
    [SerializeField][Tooltip("Minimum absolu d'intensité comparée à celle de base")] float _offsetLumiereMin = 0.15f; //#synthese
    [SerializeField][Tooltip("Maximum absolu d'intensité comparée à celle de base")] float _offsetLumiereMax = 0.25f; //#synthese
    [SerializeField][Tooltip("Valeur de vie à partir de laquelle le falloff commence")] float _falloffVieSeuil = 20f; //#synthese
    [SerializeField][Tooltip("Plage de vie utilisée pour normaliser le falloff")] float _falloffViePlage = 80f; //#synthese

    static bool _aTauxBaisseVieInit = false; //#synthese
    static bool _avaitDoubleSaut = false; //#synthese
    static bool _avaitChandelier = false; //#synthese
    static bool _avaitPropulsion = false; //#synthese
    static float _vieChandelierSauvegardee = 0; //#synthese
    bool _estReveille = false; //#synthese

    void Start()
    {
        if (!_aTauxBaisseVieInit) //#synthese
        {
            _tauxBaisseVie = _donnees.TauxBaisseViePersoInit; //#tp4
            _aTauxBaisseVieInit = true; //#synthese
        }
        _niveau = Niveau.Instance;
        if (_niveau == null)
        {
            _niveau = _niveauTuto;
            _tauxBaisseVie = _tauxBaisseVieTutoriel; //#tp4
        }
        else
        {
            _tauxBaisseVie = Mathf.Clamp(_tauxBaisseVie - (_tauxReduitParNiveau * (_donnees.NumeroNiveau - 1)), _tauxBaisseVieMin, _tauxBaisseVieMax); //#synthese
        }
        _vieChandelierRestante = _vieChandelierSauvegardee;
        _regardeADroite = true;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        transform.localScale = scale;
        _anim = GetComponent<Animator>(); //#tp4
        _niveau._interface.MiseAJourScore.AddListener(_niveau._interface.ChangerTexteScore); //#tp3
        _niveau._interface.MiseAJourScore.Invoke(); //#tp3
        _aDoubleSaut = _avaitDoubleSaut; //#synthese
        _aChandelier = _avaitChandelier; //#synthese
        _avaitPropulsion = true; //#synthese
        _aPropulsion = true; //#synthese
        if (_aChandelier) StartCoroutine(CoroutineBaisserVieChandelier(_tauxBaisseVie)); //#synthese
        _aPropulsion = _avaitPropulsion; //#synthese
        _intensiteBase = _lumierePerso.intensity;
        _sr = GetComponent<SpriteRenderer>();
        _niveau.AssignerCibleCamera(gameObject); //#tp4
        ReinitialiserVie(); //#tp3
        _vieJoueur = GetComponent<VieJoueur>(); //#tp3
        _vieJoueur.MiseAJourVieJoueur.AddListener(_vieJoueur.ReduireVieJoueur); //#tp3
        _vieJoueur.MiseAJourVieChandelier.AddListener(_vieJoueur.ReduireVieChandelier); //#tp3
        if (_vieChandelierRestante != 0) _vieJoueur.MiseAJourVieChandelier.Invoke();
        StartCoroutine(CoroutineBaisserVie(_tauxBaisseVie)); //#tp3
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Goutte3")
        {
            ToucherGoutte(10);
            Destroy(collision.gameObject);
        }
    }

    /// <summary>
    /// Fonction dessinant le gizmo du saut (avec changement de couleur selon l'état)
    /// </summary>
    void OnDrawGizmos()
    {
        if (_estAuSol) Gizmos.color = Color.green;
        else if (_aDoubleSaut && _peutDoubleSaut) Gizmos.color = Color.yellow;
        else Gizmos.color = Color.red;
        Gizmos.DrawWireCube(new Vector3(transform.position.x, transform.position.y - _decalageColliderSaut, 0), _tailleColliderSaut);
    }

    void FixedUpdate()
    {
        GererLumiere(); //#synthese
        VerifierSol(_anim);
        if (_estReveille) //#synthese (if)
        {
            // Mouvement horizontal
            if (!_estEnPropulsion)
                _rb.linearVelocity = new Vector2(_axeHorizontal * _vitesse, _rb.linearVelocityY); //#synthese (if)
            _anim.SetFloat("vitesseX", _rb.linearVelocityX); //#tp4
            OrienterSprite();
            // Logique du saut (+ double saut)
            // Si touche "sauter" est enfoncée
            if (_veutSauter)
            {
                // Vérification pour double saut
                if (_aFiniSaut && !_estAuSol && _aDoubleSaut && _peutDoubleSaut)
                {
                    // Réinitialisation du saut normal
                    _nbFramesRestant = _nbFramesMax;
                    _rb.linearVelocityY = 0;
                    _peutDoubleSaut = false;
                    _aFaitSonSaut = false; //#tp4
                }
                // Saut normal
                if (!_aFaitSonSaut) //#tp4
                {
                    if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonSaut);
                    _aFaitSonSaut = true;
                }
                _aFiniSaut = false;
                Vector2 vecteurForce = Vector2.up * _forceSaut * (float)_nbFramesRestant / _nbFramesMax;
                _rb.AddForce(vecteurForce, ForceMode2D.Impulse);
                if (_nbFramesRestant > 0) _nbFramesRestant--;
            }
            // Sinon, au toucher du sol
            else if (_estAuSol)
            {
                // Réinitialisation des composantes du saut + double saut
                _nbFramesRestant = _nbFramesMax;
                _peutDoubleSaut = true;
                if (!_aFaitSonChute) //#tp4
                {
                    if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonChute);
                    _aFaitSonChute = true;
                    _aFaitSonSaut = false;
                }
            }
            // Sinon
            else
            {
                // Aucun saut ni double saut disponible
                _nbFramesRestant = 0;
                _aFiniSaut = true;
                _aFaitSonChute = false; //#tp4
            }
            _anim.SetFloat("vitesseY", _rb.linearVelocityY); //#tp4
        }
    }

    /// <summary>
    /// Fonction appelée lors de l'appui des touches de déplacement
    /// </summary>
    /// <param name="value">value est égale à quand OnMove est appelé</param>
    void OnMove(InputValue value)
    {
        _axeHorizontal = value.Get<Vector2>().x;
        if (_estAuSol && (value.Get<Vector2>().x >= _seuilMouvementParticules || value.Get<Vector2>().x <= -_seuilMouvementParticules))
            _particulesPerso.Play(); //#tp3
        else
            _particulesPerso.Stop(); //#tp3
    }

    /// <summary>
    /// Fonction appelée lors de l'appui des touches de saut
    /// </summary>
    /// <param name="value">value est égale à quand OnJump est appelé</param>
    void OnJump(InputValue value)
    {
        _veutSauter = value.isPressed;
    }

    /// <summary>
    /// Fonction appelée lors de l'appui de la touche d'attaque.
    /// Permet d'attaquer grâce à une coroutine.
    /// </summary>
    /// <param name="value">value est égale à quand OnAttack est appelé</param>
    void OnAttack(InputValue value) //#synthese
    {
        if (_peutAttaquer && _estReveille)
            StartCoroutine(CoroutineAttaquer(_delaiAttaque));
    }

    /// <summary>
    /// Fonction appelée lors de l'appui de la touche de propulsion.
    /// Permet de se propulser grâce à une coroutine.
    /// </summary>
    /// <param name="value">value est égale à quand OnDash est appelé</param>
    void OnDash(InputValue value) //#synthese
    {
        if (_aPropulsion && _peutPropulser && _estReveille)
        {
            StartCoroutine(CoroutinePropulser(_delaiPropulsion));
        }
    }

    /// <summary>
    /// Fonction orientant le sprite horizontalement selon son axe horizontal
    /// </summary>
    void OrienterSprite()
    {
        if (_axeHorizontal < 0 && _regardeADroite)
        {
            _regardeADroite = false;
            Vector3 scale = transform.localScale;
            scale.x = -scale.x;
            transform.localScale = scale;
        }
        if (_axeHorizontal > 0 && !_regardeADroite)
        {
            _regardeADroite = true;
            Vector3 scale = transform.localScale;
            scale.x = -scale.x;
            transform.localScale = scale;
        }
    }

    /// <summary>
    /// Fonction publique appelée lorsque d'une goutte touche le personnage.
    /// Baisse la vie du personnage en fonction du dégat de la goutte.
    /// </summary>
    /// <param name="degatGoutte">Vie à soustraire à celle du personnage.</param>
    public void ToucherGoutte(float degatGoutte)
    {
        if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonDegats); //#synthese
        StartCoroutine(CoroutineChangerCouleur(_delaiChangementCouleur, Color.lightBlue)); //#synthese
        if (_vieRestante >= degatGoutte) //#tp3
        {
            VieRestante -= degatGoutte; //#tp3
            _vieJoueur.MiseAJourVieJoueur.Invoke(); //#tp3
        }
        else if (_vieRestante < degatGoutte && _vieRestante > 0) //#tp3
        {
            float degatChandelier = -(_vieRestante - degatGoutte); //#tp3
            VieRestante = 0;
            _vieJoueur.MiseAJourVieJoueur.Invoke(); //#tp3
            _vieChandelierRestante -= degatChandelier; //#tp3
            _vieJoueur.MiseAJourVieChandelier.Invoke(); //#tp3
        }
        else //#tp3
        {
            _vieChandelierRestante -= degatGoutte; //#tp3
            _vieJoueur.MiseAJourVieChandelier.Invoke(); //#tp3
        }
    }

    /// <summary>
    /// Fonction publique appelée lorsque le personnage touche un joyau.
    /// Augmente le score et redonne un peu de vie au personnnage.
    /// </summary>
    /// <param name="score">Score attribué au joueur lors de l'obtention.</param>
    /// <param name="vieRedonne">Vie redonnée au personnage par l'objet</param>
    public void ToucherJoyaux(int score, float vieRedonne) //#tp3
    {
        _donnees.Score += score;
        _niveau._interface.MiseAJourScore.Invoke();
        VieRestante += vieRedonne;
        _vieJoueur.MiseAJourVieJoueur.Invoke();
    }

    /// <summary>
    /// Fonction publique appelée lorsque le personnage touche la clé.
    /// Augmente le score.
    /// </summary>
    /// <param name="score">Score attribué au joueur lors de l'obtention.</param>
    public void ToucherClef(int score) //#tp3
    {
        _donnees.Score += score;
        _niveau._interface.MiseAJourScore.Invoke();
    }

    /// <summary>
    /// Fonction publique appelée lorsque le personnage touche l'objet du double saut.
    /// Augmente le score et active le double saut.
    /// Change également le sprite des particules du personnage (ainsi que la couleur mais c'est un secret shhhhhh... (y'a une condition pour vérifier si on a déjà l'autre amélioration))
    /// </summary>
    /// <param name="score">Score attribué au joueur lors de l'obtention.</param>
    public void ToucherDoubleSaut(int score) //#tp3
    {
        if (GestAudio.Instance != null)
        {
            foreach (PisteMusicale piste in GestAudio.Instance.TPistes) //#tp4
            {
                if (piste.Type == TypeMusique.MusiqueEvenB)
                {
                    StartCoroutine(GestAudio.Instance.CoroutineFaireFondu(piste, piste.TempsFondu, GestAudio.Instance.VolumeMax));
                    Debug.Log("<size=30><color=blue>Lancement de la musique éthérée! Double saut récupéré.</color></size>");
                }
            }
        }
        ParticleSystem.TextureSheetAnimationModule partTextSheetAnim = _particulesPerso.textureSheetAnimation;
        partTextSheetAnim.SetSprite(0, _sprParticulesDoubleSaut);
        ParticleSystem.MainModule partMain = _particulesPerso.main;
        if (!_aChandelier) partMain.startColor = _couleurPartDoubleSaut;
        Debug.Log("<size=30><color=cyan>🪽 Double saut récupéré! 🪽</color></size>");
        _aDoubleSaut = true;
        _avaitDoubleSaut = true; //#synthese
        _donnees.Score += score;
        _niveau._interface.MiseAJourScore.Invoke();
    }

    /// <summary>
    /// Fonction publique appelée lorsque le personnage touche le chandelier.
    /// Augmente le score et active le chandelier.
    /// Change également la couleur des particules.
    /// </summary>
    /// <param name="score">Score attribué au joueur lors de l'obtention.</param>
    public void ToucherChandelier(int score) //#tp3
    {
        ParticleSystem.MainModule partMain = _particulesPerso.main;
        partMain.startColor = _couleurParticulesChandelier;
        Debug.Log("<size=30><color=orange>🕯️ Chandelier récupéré! 🕯️</color></size>");
        _aChandelier = true;
        _avaitChandelier = true; //#synthese
        _donnees.Score += score;
        _niveau._interface.MiseAJourScore.Invoke();
        ReinitialiserVie();
        ActiverChandelier();
    }

    /// <summary>
    /// Fonction publique appelée lorsque le personnage touche une chandelle.
    /// Redonne toute la vie au personnage.
    /// </summary>
    public void ToucherChandelle() //#tp3
    {
        if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonChandelle); //#synthese
        ReinitialiserVie();
        _donnees.AjouterNbChandelles(-1);
        StopAllCoroutines(); //#synthese
        StartCoroutine(CoroutineChangerChandelle()); //#synthese
    }

    /// <summary>
    /// Coroutine qui baisse la vie du personnage en fonction d'un délai.
    /// Si la vie atteint 0, renvoie au tableau d'honneur (changement de scène).
    /// </summary>
    /// <param name="delai">Délai avec lequel la vie baisse.</param>
    /// <returns></returns>
    IEnumerator CoroutineBaisserVie(float delai) //#tp3
    {
        bool evenAEnCours = false;
        while (true)
        {
            if (_vieRestante <= 0 && _vieChandelierRestante <= 0)
            {
                if (Niveau.Instance != null) //#synthese
                {
                    _aTauxBaisseVieInit = false; //#synthese
                    EnleverAmeliorationsDuNiveau(); //#synthese
                    _niveau.FinDuNiveau(); //#tp4
                }
                else
                {
                    ReinitialiserVie(); //#synthese
                }
            }
            yield return new WaitForSeconds(delai);
            if (_vieRestante < _vieTotal * _tauxVieBasse) //#tp4
            {
                if (GestAudio.Instance != null)
                {
                    foreach (PisteMusicale piste in GestAudio.Instance.TPistes)
                    {
                        if (piste.Type == TypeMusique.MusiqueEvenA && !evenAEnCours)
                        {
                            StartCoroutine(GestAudio.Instance.CoroutineFaireFondu(piste, piste.TempsFondu, GestAudio.Instance.VolumeMax));
                            Debug.Log("<size=30><color=red>Lancement de la musique stressante! Vie basse!.</color></size>");
                            evenAEnCours = true;
                        }
                    }
                }
            }
            else
            {
                if (GestAudio.Instance != null)
                {
                    foreach (PisteMusicale piste in GestAudio.Instance.TPistes)
                    {
                        if (piste.Type == TypeMusique.MusiqueEvenA)
                        {
                            piste.FonduAZeroMusique();
                            evenAEnCours = true;
                        }
                    }
                }
                evenAEnCours = false;
            }
            _vieRestante -= _baisseVieParTick;
            _vieJoueur.MiseAJourVieJoueur.Invoke();
        }
    }

    /// <summary>
    /// Fonction réinitialisant la vie du personnage (lui redonne toute sa vie).
    /// </summary>
    public void ReinitialiserVie() //#tp3
    {
        VieRestante = _vieTotal;
    }

    /// <summary>
    /// Fonction qui active le chandelier en le réinitialisant et en commencant à baisser sa vie.
    /// </summary>
    void ActiverChandelier() //#tp3
    {
        ReinitialiserVieChandelier();
        _vieJoueur.MiseAJourVieChandelier.Invoke(); //#synthese
        StartCoroutine(CoroutineBaisserVieChandelier(_tauxBaisseVie));
    }

    /// <summary>
    /// Fonction réinitialisant la vie du chandelier.
    /// </summary>
    void ReinitialiserVieChandelier() //#tp3
    {
        _vieChandelierRestante = _vieChandelierTotal;
    }

    /// <summary>
    /// Coroutine servant à baisser la vie du chandelier seulement si la vie principale du personnage est déjà écoulée.
    /// Baisse la vie du chandelier selon un délai.
    /// </summary>
    /// <param name="delai">Délai avec lequel la vie du chandelier baisse.</param>
    /// <returns></returns>
    IEnumerator CoroutineBaisserVieChandelier(float delai) //#tp3
    {
        while (true)
        {
            yield return new WaitForSeconds(delai);
            if (_vieRestante <= 0)
            {
                _vieChandelierRestante -= _baisseVieChandelierParTick;
                _vieChandelierSauvegardee = _vieChandelierRestante;
                _vieJoueur.MiseAJourVieChandelier.Invoke();
            }
        }
    }

    /// <summary>
    /// Coroutine permettant au personnage de tirer une flamme devant lui en déclenchant ses animations.
    /// </summary>
    /// <param name="delaiReAttaquer">Délai avec lequel le personnage peut redéclencher une attaque</param>
    /// <returns></returns>
    IEnumerator CoroutineAttaquer(float delaiReAttaquer) //#synthese
    {
        _anim.SetBool("estEnAttaque", true);
        if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(_sonAttaque);
        if (_vieRestante > 0.001f)
            VieRestante -= _coutDeVieAttaque;
        else
            _vieChandelierRestante -= _coutDeVieAttaque;
        GameObject projectile = Instantiate(_prefabFlamme, transform.position, Quaternion.identity);
        float derniereDirection = _regardeADroite ? 1 : -1;
        projectile.GetComponent<ProjectileFlamme>().Direction = new(derniereDirection, 0);
        _peutAttaquer = false;
        yield return new WaitForSeconds(delaiReAttaquer);
        _anim.SetBool("estEnAttaque", false);
        _peutAttaquer = true;
    }

    /// <summary>
    /// Fonction qui gère l'intensité et le "falloff" de la lumière du personnage en fonction de sa vie restante.
    /// </summary>
    void GererLumiere() //#synthese
    {
        _lumierePerso.intensity = Mathf.Clamp(_lumierePerso.intensity + Random.Range(-_variationLumiere, _variationLumiere), _intensiteBase - _offsetLumiereMin, _intensiteBase + _offsetLumiereMax);
        _lumierePerso.falloffIntensity = 1 - Mathf.Clamp01((_vieRestante - _falloffVieSeuil) / _falloffViePlage);
    }

    /// <summary>
    /// Coroutine permettant au personnage de se propulser vers l'avant à un certain intervalle.
    /// Déclenche également les animations de propulsion.
    /// </summary>
    /// <param name="delaiPropulsion">Délai avec lequel le personnage peut redéclencher une propulsion</param>
    /// <returns></returns>
    IEnumerator CoroutinePropulser(float delaiPropulsion) //#synthese
    {
        _estEnPropulsion = true;
        _anim.SetBool("estEnDash", true);
        float derniereDirection = _regardeADroite ? 1 : -1;
        _rb.AddForce(new(_forcePropulsion * derniereDirection, 0), ForceMode2D.Impulse);
        _peutPropulser = false;
        yield return new WaitForSeconds(_dureePausePropulsion);
        _anim.SetBool("estEnDash", false);
        _estEnPropulsion = false;
        yield return new WaitForSeconds(delaiPropulsion);
        _peutPropulser = true;
    }

    /// <summary>
    /// Coroutine qui interchange rapidement la couleur du personnage.
    /// </summary>
    /// <returns></returns>
    IEnumerator CoroutineChangerCouleur(float delai, Color couleur) //#synthese
    {
        Color couleurBase = Color.white;
        _sr.color = couleur;
        yield return new WaitForSeconds(delai);
        _sr.color = couleurBase;
        yield return new WaitForSeconds(delai);
        _sr.color = couleur;
        yield return new WaitForSeconds(delai);
        _sr.color = couleurBase;
        yield return new WaitForSeconds(delai);
        _sr.color = couleur;
        yield return new WaitForSeconds(delai);
        _sr.color = couleurBase;
    }

    /// <summary>
    /// Fonction publique permettant de lier et de rediriger la caméra sur le personnage.
    /// </summary>
    public void ReinitialiserCameraSurPerso() //#synthese
    {
        _camera.Follow = transform;
    }

    /// <summary>
    /// Fonction publique qui "allume" la lumière du personnage.
    /// </summary>
    public void AllumerLumiere() //#synthese
    {
        _lumierePerso.enabled = true;
    }

    /// <summary>
    /// Fonction publique permettant de réinitialiser les pouvoirs de double saut, du chandelier et de propulsion du personnage à zéro.
    /// </summary>
    public static void EnleverAmeliorationsDuNiveau() //#synthese
    {
        _avaitDoubleSaut = false;
        _avaitChandelier = false;
        _avaitPropulsion = false;
        _vieChandelierSauvegardee = 0;
    }

    /// <summary>
    /// Coroutine servant à désactiver et à préparer le personnage pour en instancier un nouveau.
    /// Déclenche l'animation de mort du personnage.
    /// </summary>
    /// <returns></returns>
    IEnumerator CoroutineChangerChandelle() //#synthese
    {
        Destroy(GetComponent<PlayerInput>());
        Destroy(GetComponent<VieJoueur>());
        Destroy(GetComponent<AudioSource>());
        _lumierePerso.enabled = false;
        _particulesPerso.Stop();
        _particulesPerso.Clear();
        _sr.color = Color.white;
        yield return new WaitUntil(() => _estAuSol);
        _anim.SetBool("estFondu", true);
        Destroy(GetComponent<Collider2D>());
        Destroy(_rb);
        _estReveille = false;
        Destroy(this);
    }

    /// <summary>
    /// Fonction publique servant à activer les fonctionnalités interactives du personnage.
    /// </summary>
    public void ReveillerPerso() //#synthese
    {
        _estReveille = true;
    }
}