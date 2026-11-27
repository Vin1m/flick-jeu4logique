using UnityEngine;
/// <summary>
/// Scriptable object contenant les informations du niveau.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
[CreateAssetMenu(fileName = "SONiveau", menuName = "Scriptable Objects/SONiveau")]
public class SONiveau : ScriptableObject
{
    [SerializeField][Tooltip("Numéro du niveau en cours")] int _numeroNiveau = 1;
    public int NumeroNiveau
    {
        get{return _numeroNiveau; } 
        set{_numeroNiveau = Mathf.Clamp(value, 1, int.MaxValue);}
    }
    [SerializeField][Tooltip("Score total du joueur")] int _score = 0;
    public int Score
    {
        get{return _score; } 
        set{_score = value;}
    }
    int _tempsRestant = 0;
    public int TempsRestant
    {
        get{return _tempsRestant; } 
        set{_tempsRestant = value;}
    }
    int _nbChandelles = 0; //#tp4
    public int NbChandelles { get => _nbChandelles; set => _nbChandelles = Mathf.Clamp(value, 0, int.MaxValue); } //#tp4

    [SerializeField][Tooltip("Taux originel avec lequel la vie du joueur baisse au début d'un niveau")] float _tauxBaisseViePersoInit = 0.01f;
    public float TauxBaisseViePersoInit { get => _tauxBaisseViePersoInit; set => _tauxBaisseViePersoInit = value; }
    

    /// <summary>
    /// Fonction publique servant à réinitialiser le numéro du niveau et le score.
    /// </summary>
    public void ReinitialiserNiveau()
    {
        _numeroNiveau = 1;
        _score = 0;
        ReinitialiserNbChandelles();
    }
    /// <summary>
    /// Fonction publique servant à réinitialiser le nombre de chandelles présentes dans un niveau.
    /// </summary>
    public void ReinitialiserNbChandelles() //#tp4
    {
        _nbChandelles = 0;
    }
    /// <summary>
    /// Fonction publique servant à ajouter un nombre de chandelle au nombre total de chandelles dans le niveau.
    /// </summary>
    /// <param name="nbChandelles"></param>
    public void AjouterNbChandelles(int nbChandelles) //#tp4
    {
        NbChandelles += nbChandelles;
    }
    /// <summary>
    /// Fonction publique qui calcule le nombre de points bonus pour le temps restant et qui le retourne.
    /// </summary>
    /// <param name="mult">Nombre de points par seconde restante</param>
    /// <returns></returns>
    public int CalculerScoreTemps(int mult) //#tp4
    {
        return _tempsRestant*mult;
    }
    /// <summary>
    /// Fonction publique qui calcule le nombre de points bonus pour les chandelles restantes et qui le retourne.
    /// </summary>
    /// <param name="mult">Nombre de points pour chaque chandelle restante</param>
    /// <returns></returns>
    public int CalculerScoreChandelles(int mult) //#tp4
    {
        return _nbChandelles*mult;
    }
    /// <summary>
    /// Fonction publique qui calcule le score total lorsqu'additonné avec les points bonus du niveau et qui retourne ce score total.
    /// </summary>
    /// <param name="multTemps"></param>
    /// <param name="multChandelles"></param>
    /// <returns></returns>
    public int CalculerScoreFinal(int multTemps, int multChandelles) //#tp4
    {
        _score += CalculerScoreTemps(multTemps) + CalculerScoreChandelles(multChandelles);
        return _score;
    }
}
