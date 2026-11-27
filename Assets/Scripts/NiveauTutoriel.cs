using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Classe qui gère le niveau tutoriel.
/// Hérite de Niveau.
/// Gère principalement l'interface et le temps restant du niveau.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class NiveauTutoriel : Niveau
{
    [SerializeField][Tooltip("Temps total du niveau tutoriel")] int _tempsNiveau = 100;
    void Awake()
    {
        _donnees.NumeroNiveau = 0;
        _interface = GetComponent<Interface>();
        GererUI();
        StartCoroutine(CoroutineDecompteTemps(1));
        if (GestAudio.Instance != null)
        {
            foreach (PisteMusicale piste in GestAudio.Instance.TPistes) //#tp4
            {
                piste.JouerMusique();
                if (piste.Type != TypeMusique.MusiqueBase) piste.SilencerMusique();
            }
        }
    }
    /// <summary>
    /// Fonction qui gère l'interface du niveau tutoriel.
    /// </summary>
    override protected void GererUI()
    {
        int tempsNiveau = _tempsNiveau;
        _donnees.TempsRestant = tempsNiveau;
        _interface.MiseAJourTemps.AddListener(_interface.ChangerTexteTemps);
        _interface.MiseAJourTemps.Invoke();
        _interface.MiseAJourNumNiveau.AddListener(_interface.ChangerTexteNiveau);
        _interface.MiseAJourNumNiveau.Invoke();
    }
    /// <summary>
    /// Fonction qui réinitialise l'interface du niveau tutoriel ainsi que les données pour le jeu principal.
    /// </summary>
    public void ReinitialiserNiveau()
    {
        _interface.ReinitialiserImagesUI();
        _donnees.ReinitialiserNiveau();
    }
    /// <summary>
    /// Fonction permettant de finir le tutoriel en ramenant au menu, comme si l'on changeait le niveau dans le jeu normal.
    /// </summary>
    override public void ChangerNiveau() //#tp4
    {
        ReinitialiserNiveau();
        if (GestAudio.Instance != null) foreach (PisteMusicale piste in GestAudio.Instance.TPistes) piste.FonduAZeroMusique(); //#tp4
        SceneManager.LoadScene("Menu");
    }
}
