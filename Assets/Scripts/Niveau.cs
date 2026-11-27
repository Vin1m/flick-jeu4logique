using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Collections;
using Unity.Cinemachine;
/// <summary>
/// Classe qui controle tout ce qui est en lien avec le niveau.
/// Gère l'instanciation des salles avec les tilemaps ainsi que les objets.
/// Gère également le temps restant du niveau et le changement de scène à la fin du niveau.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
[DefaultExecutionOrder(-1)]
public class Niveau : MonoBehaviour
{
    [Header("Données")]
    [SerializeField][Tooltip("Données du niveau")] protected SONiveau _donnees; //#tp3

    [Header("Préparation")]
    [SerializeField][Tooltip("Tableau des salles à instancier dans le niveau (choisies aléatoirement)")] GameObject[] _tSallesPrefabs; // Champ sérialisé du tableau de prefabs des salles à instancier dans le niveau (aléatoirement)
    [SerializeField][Tooltip("Tilemap sur laquelle toutes les tuiles sont déposées")] Tilemap _tilemap; // Champ sérialisé de la tilemap principale du niveau sur laquelle toutes les tuiles vont être déposées
    [SerializeField][Tooltip("Tuile utilisée pour créer les contours du niveau")] TileBase _tuileContour; // Champ sérialisé de la tuile qui servira à générer un contour au niveau

    [Header("Niveau")]
    [SerializeField][Tooltip("Taille des premiers niveaux avant d'atteindre la hauteur maximale de ceux-ci")] Vector2Int[] _tTaillesDesNiveaux; // Tableau des tailles (en nombre de salles) des niveaux, avant que le x augmente de 1 à chaque niveau suivant
    [SerializeField][Tooltip("Hauteur maximale des niveaux")] int _hauteurMax = 3;   // Hauteur maximale du niveau (en nombre de salles)
    [SerializeField][Tooltip("Temps minimum du niveau sans les salles")] int _tempsBase = 20; // Temps de base par niveau (avant les temps de chacune des salles)
    [SerializeField][Tooltip("Temps alloué pour une salle")] int _tempsParSalle = 10; // Temps à rajouter pour chaque salle dans le niveau

    [Header("Objets")]
    [SerializeField][Tooltip("Conteneur dans lequel les joyaux seront instanciés")] Transform _conteneurJoyaux; //#tp3
    [SerializeField][Tooltip("Prefab de la clé qui sera instancié")] GameObject _prefabClef; //#tp3
    [SerializeField][Tooltip("Prefab de la porte qui sera instancié")] GameObject _prefabPorte; //#tp3
    GameObject _porteDuNiveau; //#tp3
    [SerializeField][Tooltip("Prefab des joyaux qui sera instancié")] GameObject _prefabJoyaux; //#tp3
    [SerializeField][Tooltip("Nombre de joyaux qui peut être instancié par salle")] int _nbJoyauxParSalle = 3; //#tp3
    [Range(0, 100)][SerializeField][Tooltip("Probabilité d'apparence d'un joyau dans le niveau")] int _probabiliteApparenceJoyaux = 100; //#tp3
    [SerializeField][Tooltip("Prefab du double saut qui sera instancié")] GameObject _prefabDoubleSaut; //#tp3
    [Range(0, 100)][SerializeField][Tooltip("Probabilité d'apparence du double saut dans le niveau")] int _probabiliteApparenceDoubleSaut = 100; //#tp3
    [SerializeField][Tooltip("Prefab du chandelier qui sera instancié")] GameObject _prefabChandelier; //#tp3
    [Range(0, 100)][SerializeField][Tooltip("Probabilité d'apparence du chandelier dans le niveau")] int _probabiliteApparenceChandelier = 100; //#tp3
    [SerializeField][Tooltip("Prefab de l'ennemi qui sera présent dans les niveaux")] GameObject _prefabEnnemi; //#synthese
    [SerializeField][Tooltip("Nombre d'ennemi présent à chaque niveau")] int _nbEnnemiParNiveau = 1; //#synthese

    [Header("Caméra")]
    [SerializeField][Tooltip("Objet ayant le Collider2D utilisée pour confiner la caméra")] GameObject _objetColliderCamera; //#tp4
    [SerializeField][Tooltip("Collider2D utilisée pour confiner la caméra")] CinemachineCamera _cameraPerso; //#tp4
    CinemachineConfiner2D _confineurCamera; //#tp4
    Salle _salle; // Référence à Salle pour accéder à la Taille d'une salle
    public Interface _interface; //#tp3
    List<Vector2Int> _lesPosLibres = new List<Vector2Int>(); //#tp3
    List<Vector2Int> _lesPosSurReperes = new List<Vector2Int>(); //#tp3
    List<Vector2Int> _lesPosEnnemis = new List<Vector2Int>(); //#tp3
    int _nbSalles; //#tp3
    ChangementScene _changementScene; //#tp3
    bool _estCoteGaucheClef = true; //#tp3

    static Niveau _instance; //#tp3
    static public Niveau Instance => _instance; //#tp3


    void Awake()
    {
        if (_instance != null) //#tp3
        {
            Destroy(gameObject);
            return;
        }
        _instance = this; //#tp3

        _interface = GetComponent<Interface>(); //#tp3
        _changementScene = GetComponent<ChangementScene>(); //#tp3
        if (_donnees.NumeroNiveau <= _tTaillesDesNiveaux.Length) _nbSalles = _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].x * _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].y; //#tp3
        else _nbSalles = (_tTaillesDesNiveaux[_tTaillesDesNiveaux.Length - 1].x * _tTaillesDesNiveaux[_tTaillesDesNiveaux.Length - 1].y) + (3 * (7-_donnees.NumeroNiveau)); //#synthese

        _confineurCamera = _cameraPerso.GetComponent<CinemachineConfiner2D>(); //#tp4

        GererUI();
        InstancierSalles();
        GenererContour();
        AjusterCamera(); //#tp4
        TrouverPosLibres(); //#tp3
        PlacerLesJoyaux(); //#tp3
        PlacerAmeliorations(); //#tp3
        PlacerEnnemis(); //#synthese

        StartCoroutine(CoroutineDecompteTemps(1)); //#tp3

        if (GestAudio.Instance != null) //#synthese
        {
            foreach (PisteMusicale piste in GestAudio.Instance.TPistes) //#tp4
            {
                piste.JouerMusique();
                if (piste.Type != TypeMusique.MusiqueBase) piste.SilencerMusique();
            }
        }


    }
    void OnApplicationQuit() //#tp3
    {
        _interface.ReinitialiserImagesUI();
        _donnees.ReinitialiserNiveau();
    }
    /// <summary>
    /// Fonction qui sert à gerer le UI de Niveau et donc les textes.
    /// Inclus les calculations pour le temps du niveau en fonction de la taille (en nombre de salle) du niveau.
    /// </summary>
    protected virtual void GererUI()
    {
        // Le temps du niveau
        int tempsNiveau;
        // Le décalage en x des salles après la fin du tableau _tTaillesDesNiveaux pour allonger le niveau
        int decalageX = _donnees.NumeroNiveau - _tTaillesDesNiveaux.Length;
        // En vérifiant si on est toujours dans le tableau _tTaillesDesNiveaux, on additionne le temps de base avec le temps par salle pour chaque salle en se basant sur _tTailleDesNiveaux...
        if (_donnees.NumeroNiveau <= _tTaillesDesNiveaux.Length) tempsNiveau = _tempsBase + _tempsParSalle * _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].x * _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].y;
        // Sinon on fait la même chose mais en se basant sur le dernier niveau en plus du décalage en x (et la _hauteurMax)
        else tempsNiveau = _tempsBase + _tempsParSalle * (_tTaillesDesNiveaux[_tTaillesDesNiveaux.Length - 1].x + decalageX) * _hauteurMax;
        // Mettre à jour le texte
        _donnees.TempsRestant = tempsNiveau;
        _interface.MiseAJourTemps.AddListener(_interface.ChangerTexteTemps);
        _interface.MiseAJourTemps.Invoke();
        _interface.MiseAJourNumNiveau.AddListener(_interface.ChangerTexteNiveau);
        _interface.MiseAJourNumNiveau.Invoke();
        _interface.MiseAJourScore.AddListener(_interface.ChangerTexteNiveau); //#tp4
        _interface.MiseAJourScore.Invoke(); //#tp4
    }
    /// <summary>
    /// Fonction qui instancie les salles dans le niveau.
    /// Instancie également la clé et la porte.
    /// </summary>
    void InstancierSalles()
    {
        // Get une salle pour accéder à la taille
        _salle = _tSallesPrefabs[0].GetComponent<Salle>();
        // Vector2Int de la taille (petit calcul avec taille de la salle + bordure)
        Vector2Int tailleAvecUneBordure = _salle.Taille - Vector2Int.one;
        // Le décalage en x des salles après la fin du tableau _tTaillesDesNiveaux pour allonger le niveau
        int decalageX = _donnees.NumeroNiveau - _tTaillesDesNiveaux.Length;
        // En vérifiant si on est toujours dans le tableau _tTaillesDesNiveaux, 
        // exécution d'une double boucle servant à instancier chacune des salles aléatoirement dans le niveau à chaque x et y en fonction de la taille du niveau
        if (_donnees.NumeroNiveau <= _tTaillesDesNiveaux.Length)
        {
            // Ici est gérée la position de la clef dans le niveau
            DeterminerCoteClef(); //#tp3
            int posClefX; //#tp3
            if (_estCoteGaucheClef) posClefX = 0; //#tp3
            else posClefX = _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].x - 1; //#tp3
            Vector2Int posClef = new(posClefX, Random.Range(0, _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].y)); //#tp3
            Debug.Log("Clé: " + posClef); //#tp3
            // Puis la position de la porte dans le niveau
            int posPorteX; //#tp3
            if (_estCoteGaucheClef) posPorteX = _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].x - 1; //#tp3
            else posPorteX = 0; //#tp3
            Vector2Int posPorte = new(posPorteX, Random.Range(0, _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].y)); //#tp3
            Debug.Log("Porte: " + posPorte); //#tp3
            // On commence l'instantiation des salles
            for (int y = 0; y < _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].y; y++)
            {
                for (int x = 0; x < _tTaillesDesNiveaux[_donnees.NumeroNiveau - 1].x; x++)
                {
                    Vector2 pos = new(x * tailleAvecUneBordure.x, y * tailleAvecUneBordure.y);
                    GameObject salle = Instantiate(_tSallesPrefabs[Random.Range(0, _tSallesPrefabs.Length)], pos, Quaternion.identity, transform);
                    Salle scriptSalle = salle.GetComponent<Salle>();
                    salle.name = $"Salle_{x}_{y}";
                    if (scriptSalle._reperePiege != null) _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(scriptSalle._reperePiege.position)); //#tp3
                    _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(scriptSalle._repereChandelle.position)); //#tp3
                    _lesPosEnnemis.Add((Vector2Int)Vector3Int.FloorToInt(scriptSalle._repereEnnemi.position)); //#synthese
                    //Instantiation de la clé et de la porte
                    if (new Vector2Int(x, y) == posClef) //#tp3
                    {
                        Vector3 posClefDansSalle = scriptSalle._repereClef.position; //#tp3
                        Instantiate(_prefabClef, posClefDansSalle, Quaternion.identity, transform); //#tp3
                        _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(posClefDansSalle)); //#tp3
                    }
                    if (new Vector2Int(x, y) == posPorte) //#tp3
                    {
                        Vector3 posPorteDansSalle = scriptSalle._reperePorte.position + new Vector3(0,0.4f,0); //#tp3  //#synthese
                        _porteDuNiveau = Instantiate(_prefabPorte, posPorteDansSalle, Quaternion.identity, transform); //#tp3
                        _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(posPorteDansSalle)); //#tp3
                    }
                }
            }
        }
        // Sinon même chose mais en se basant sur le dernier niveau + le décalage en x et la _hauteurMax
        else
        {
            // Ici est gérée la position de la clef dans le niveau
            DeterminerCoteClef(); //#tp3
            int posClefX; //#tp3
            if (_estCoteGaucheClef) posClefX = 0; //#tp3
            else posClefX = _tTaillesDesNiveaux[_tTaillesDesNiveaux.Length-1].x + (_donnees.NumeroNiveau-6); //#tp3
            Vector2Int posClef = new(posClefX, Random.Range(0, 3)); //#tp3
            Debug.Log("Clé: " + posClef); //#tp3
            // Puis la position de la porte dans le niveau
            int posPorteX; //#tp3
            if (_estCoteGaucheClef) posPorteX = _tTaillesDesNiveaux[_tTaillesDesNiveaux.Length-1].x + (_donnees.NumeroNiveau-6); //#tp3
            else posPorteX = 0; //#tp3
            Vector2Int posPorte = new(posPorteX, Random.Range(0, 3)); //#tp3
            Debug.Log("Porte: " + posPorte); //#tp3
            for (int y = 0; y < _hauteurMax; y++)
            {
                for (int x = 0; x < _tTaillesDesNiveaux[_tTaillesDesNiveaux.Length - 1].x + decalageX; x++)
                {
                    Vector2 pos = new(x * tailleAvecUneBordure.x, y * tailleAvecUneBordure.y);
                    GameObject salle = Instantiate(_tSallesPrefabs[Random.Range(0, _tSallesPrefabs.Length)], pos, Quaternion.identity, transform);
                    Salle scriptSalle = salle.GetComponent<Salle>();
                    salle.name = $"Salle_{x}_{y}";
                    if (scriptSalle._reperePiege != null) _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(scriptSalle._reperePiege.position)); //#tp3
                    _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(scriptSalle._repereChandelle.position)); //#tp3
                    _lesPosEnnemis.Add((Vector2Int)Vector3Int.FloorToInt(scriptSalle._repereEnnemi.position)); //#synthese
                    //Instantiation de la clé et de la porte
                    if (new Vector2Int(x, y) == posClef) //#tp3
                    {
                        Vector3 posClefDansSalle = scriptSalle._repereClef.position; //#tp3
                        Instantiate(_prefabClef, posClefDansSalle, Quaternion.identity, transform); //#tp3
                        _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(posClefDansSalle)); //#tp3
                    }
                    if (new Vector2Int(x, y) == posPorte) //#tp3
                    {
                        Vector3 posPorteDansSalle = scriptSalle._reperePorte.position + new Vector3(0,0.4f,0); //#tp3 //#synthese
                        _porteDuNiveau = Instantiate(_prefabPorte, posPorteDansSalle, Quaternion.identity, transform); //#tp3
                        _lesPosSurReperes.Add((Vector2Int)Vector3Int.FloorToInt(posPorteDansSalle)); //#tp3
                    }
                }
            }
        }

    }
    /// <summary>
    /// Fonction qui génère un contour autour du niveau en fonction des bounds du tilemap du niveau.
    /// </summary>
    protected virtual void GenererContour()
    {
        // Get les bounds du tilemap
        BoundsInt bounds = _tilemap.cellBounds;

        // Double boucle qui vérifie si on est aux extrémités des bounds de la tilemap du niveau...
        // pour y coller la tuile de contour. 
        for (int y = bounds.yMin; y < bounds.yMax; y++)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int pos = new(x, y);
                if (x == bounds.xMin || x == bounds.xMax - 1 || y == bounds.yMin || y == bounds.yMax - 1) _tilemap.SetTile(pos, _tuileContour);
            }
        }
    }
    /// <summary>
    /// Fonction publique permettant à un objet de donner sa tilemap et sa position (décalage) pour coller ses tuiles sur la tilemap du niveau.
    /// </summary>
    /// <param name="tilemap">Le tilemap sur duquel on prend toutes les tuiles (pour les coller sur celui du niveau)</param>
    /// <param name="decalage">Le décalage de l'objet par rapport au niveau (en général sa position)</param>
    public void CollerTuiles(Tilemap tilemap, Vector3Int decalage)
    {
        // Get les bounds de la tilemap du niveau
        BoundsInt bounds = tilemap.cellBounds;
        // Pour toutes les tuiles dans les bounds en y et en x...
        // Get la tuile dans le tilemap et colle là au même endroit avec le décalage dans la tilemap du niveau
        for (int y = bounds.yMin; y < bounds.yMax; y++)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int pos = new(x, y);
                TileBase tuile = tilemap.GetTile(pos);
                if (tuile != null) _tilemap.SetTile(pos + decalage, tuile);
            }
        }
    }
    /// <summary>
    /// Fonction servant à trouver les positions libres dans le niveau.
    /// </summary>
    void TrouverPosLibres() //#tp3
    {
        BoundsInt bounds = _tilemap.cellBounds;
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector2Int posTuile = new Vector2Int(x, y);
                TileBase tuile = _tilemap.GetTile((Vector3Int)posTuile);
                if (tuile == null) _lesPosLibres.Add(posTuile);
            }
        }
        foreach (Vector2Int pos in _lesPosSurReperes)
        {
            _lesPosLibres.Remove(pos);
        }
    }
    /// <summary>
    /// Fonction servant à placer les joyaux dans le niveau en fonction des places libres.
    /// </summary>
    void PlacerLesJoyaux() //#tp3
    {
        int nbJoyaux = _nbJoyauxParSalle * _nbSalles;
        for (int i = 0; i < nbJoyaux; i++)
        {
            int numAlea = Random.Range(0, 101);
            Vector2Int pos = ObtenirUnePosLibre();
            Vector3 pos3 = (Vector3)(Vector2)pos + _tilemap.transform.position + _tilemap.tileAnchor;
            if (numAlea <= _probabiliteApparenceJoyaux) Instantiate(_prefabJoyaux, pos3, Quaternion.identity, _conteneurJoyaux);

            if (_lesPosLibres.Count == 0) { Debug.LogWarning("Aucun espace libre"); break; }
        }
    }
    /// <summary>
    /// Fonction servant à placer les améliorations dans le niveau en fonction des places libres.
    /// </summary>
    void PlacerAmeliorations()
    {
        int numAlea = Random.Range(0, 101);
        if (numAlea <= _probabiliteApparenceDoubleSaut)
        {
            Vector2Int pos = ObtenirUnePosLibre();
            Vector3 pos3 = (Vector3)(Vector2)pos + _tilemap.transform.position + _tilemap.tileAnchor;
            Instantiate(_prefabDoubleSaut, pos3, Quaternion.identity);
        }
        numAlea = Random.Range(0, 101);
        if (numAlea <= _probabiliteApparenceChandelier)
        {
            Vector2Int pos = ObtenirUnePosLibre();
            Vector3 pos3 = (Vector3)(Vector2)pos + _tilemap.transform.position + _tilemap.tileAnchor;
            Instantiate(_prefabChandelier, pos3, Quaternion.identity);
        }
    }
    /// <summary>
    /// Fonction retournant une position libre précise (en Vector2Int) dans le niveau en l'enlevant des positions libres par la suite.
    /// </summary>
    Vector2Int ObtenirUnePosLibre() //#tp3
    {
        int indexPosLibre = Random.Range(0, _lesPosLibres.Count);
        Vector2Int pos = _lesPosLibres[indexPosLibre];
        _lesPosLibres.Remove(pos);
        return pos;
    }
    /// <summary>
    /// Fonction déterminant de quel coté la clé sera instanciée.
    /// </summary>
    void DeterminerCoteClef() //#tp3
    {
        int nbCote = Random.Range(0, 2);
        if (nbCote == 0) _estCoteGaucheClef = true;
        else _estCoteGaucheClef = false;
    }
    /// <summary>
    /// Fonction servant à passer au niveau suivant quand celui-ci est battu.
    /// </summary>
    virtual public void ChangerNiveau() //#tp3
    {
        _donnees.NumeroNiveau++;
        _interface.ReinitialiserImagesUI();
        if (GestAudio.Instance != null) foreach (PisteMusicale piste in GestAudio.Instance.TPistes) piste.FonduAZeroMusique(); //#tp4 //#synthese
        _changementScene.ChangerScene("PointsBonus");
    }
    /// <summary>
    /// Coroutine servant à faire s'écouler le temps.
    /// Si le temps s'écoule, réinitialise l'interface et envoie au tableau d'honneur.
    /// </summary>
    /// <param name="delai">Délai avec lequel le temps s'écoule en secondes (normalement 1 seconde)</param>
    /// <returns></returns>
    protected IEnumerator CoroutineDecompteTemps(int delai) //#tp3
    {
        while (true)
        {
            yield return new WaitForSeconds(delai);
            if (_donnees.TempsRestant < 1)
            {
                FinDuNiveau(); //#tp4
            }
            else
            {
                ChangerTempsRestant(-1);
                _interface.MiseAJourTemps.Invoke();
            }
        }

    }
    /// <summary>
    /// Fonction ajoutant un nombre de secondes au temps restant du niveau
    /// </summary>
    /// <param name="nbSecondes">Nombre de secondes à ajouter (peut être négatif).</param>
    void ChangerTempsRestant(int nbSecondes) //#tp3
    {
        _donnees.TempsRestant += nbSecondes;
    }
    /// <summary>
    /// Fonction publique servant à ouvrir la porte.
    /// </summary>
    public void OuvrirPorte() //#tp3
    {
        if (_porteDuNiveau == null) _porteDuNiveau = GetComponentInChildren<Porte>().gameObject;
        _porteDuNiveau.GetComponent<Porte>().OuvrirPorte();
    }
    /// <summary>
    /// Fonction permettant d'ajuster la caméra au confineur et au centre de celui-ci.
    /// </summary>
    void AjusterCamera() //#tp4
    {
        _objetColliderCamera.GetComponent<BoxCollider2D>().size = (Vector3)_tilemap.cellBounds.size;
        Vector2 centreTilemap = _tilemap.cellBounds.center;
        _objetColliderCamera.GetComponent<BoxCollider2D>().offset = centreTilemap;
        _confineurCamera.InvalidateBoundingShapeCache();
    }
    /// <summary>
    /// Fonction publique permettant d'assigner une cible à suivre à la caméra du perso.
    /// </summary>
    /// <param name="cible">Cible à suivre par la caméra</param>
    public void AssignerCibleCamera(GameObject cible) //#tp4
    {
        _cameraPerso.Follow = cible.transform;
    }
    /// <summary>
    /// Courte fonction permettant d'ajouter une chandelle au nombre de chandelles du niveau dans les données du niveau.
    /// </summary>
    public void AjouterUneChandelle() //#tp4
    {
        _donnees.AjouterNbChandelles(1);
    }
    /// <summary>
    /// Courte fonction regroupant les éléments à effectuer pendant la fin du niveau, lorsque le personnage meurt ou qu'il ne reste plus de temps.
    /// Change ensuite de scène.
    /// </summary>
    public void FinDuNiveau() //#tp4
    {
        _interface.ReinitialiserImagesUI();
        if (GestAudio.Instance != null) foreach (PisteMusicale piste in GestAudio.Instance.TPistes) piste.FonduAZeroMusique(); //#tp4 //#synthese
        if (Instance != null) _changementScene.ChangerScene("TableauDHonneur"); //#synthese
    }
    /// <summary>
    /// Fonction qui place le bon nombre d'ennemis dans le niveau sur des repères aléatoirement.
    /// </summary>
    void PlacerEnnemis() //#synthese
    {
        for (int i =0; i < _nbEnnemiParNiveau * _donnees.NumeroNiveau-1; i++)
            {
                int numAlea = Random.Range(0,_lesPosEnnemis.Count-1);
                Instantiate(_prefabEnnemi,(Vector3Int)_lesPosEnnemis[numAlea], Quaternion.identity, transform);
                _lesPosEnnemis.RemoveAt(numAlea);
            }
    }
}
