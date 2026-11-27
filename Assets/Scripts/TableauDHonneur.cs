using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Classe qui gère en entier la scène TableauDHonneur.
/// Affiche les données du SOSauvegarde en y intégrant le score du joueur, en le gardant seulement s'il est dans le top cinq.
/// S'occupe d'enregistrer les données si le cas se présente.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class TableauDHonneur : MonoBehaviour
{
    [SerializeField][Tooltip("Scriptable object des données de sauvegarde")] SOSauvegarde _donneesSauvegarde;
    [SerializeField][Tooltip("Scriptable object des données du niveau, inculant le score du joueur")] SONiveau _donnees;
    [SerializeField][Tooltip("Panel dans lequel les panels des scores seront instanciés")] GameObject _panelMeilleursScores;
    [SerializeField][Tooltip("Prefab d'un panel contenant le nom et le score d'un joueur")] GameObject _prefabPanelScore;
    [SerializeField][Tooltip("Bouton menant au menu dans la scène")] Button _boutonMenu;
    [SerializeField][Tooltip("Couleur de contraste utilisée pour démarquer le score du joueur lorsqu'il est dans le top 5")] Color _couleurGagnant;


    List<int> _tMeilleursScores = new();
    List<string> _tMeilleursJoueurs = new();

    List<GameObject> _tPanelsMeilleursScores = new List<GameObject>();

    int _posScoreJoueur = 0;
    GameObject _paneljoueur;

    void Awake()
    {   
        _donneesSauvegarde.LireFichier();
        _tMeilleursJoueurs = new List<string>(_donneesSauvegarde.TMeilleursJoueurs);
        _tMeilleursScores = new List<int>(_donneesSauvegarde.TMeilleursScores);
        AjouterScoreJoueur();
        InstancierPanels();
        PlacerPanels();
        if (_posScoreJoueur < 5) _boutonMenu.interactable = false;
        _donnees.ReinitialiserNiveau();
    }
    /// <summary>
    /// Fonction permettant d'ajouter le score du joueur ainsi que le nom "Toi" aux bonnes positions dans les listes des noms et des scores.
    /// </summary>
    void AjouterScoreJoueur()
    {
        int scoreJoueur = _donnees.Score;
        int pos = 0;
        while (pos < _tMeilleursScores.Count && _tMeilleursScores[pos] >= scoreJoueur)
        {
            pos++;
        }
        _posScoreJoueur = pos;
        _tMeilleursScores.Insert(_posScoreJoueur, scoreJoueur);
        _tMeilleursJoueurs.Insert(_posScoreJoueur, "Toi");
    }
    /// <summary>
    /// Fonction qui s'occupe d'instancier tous les panels de scores avec les scores et les noms sauvegardés, ainsi que le panel avec les infos du joueur.
    /// Si le joueur se trouve dans le top cinq, lui permet d'enregistrer ses données dans le SOSauvegarde.
    /// Enlève tout autre score qui peut se trouver après la position 6.
    /// </summary>
    void InstancierPanels()
    {
        for (int i = 0; i < _tMeilleursScores.Count; i++)
        {
            int score = _tMeilleursScores[i];
            GameObject panel = Instantiate(_prefabPanelScore);
            panel.GetComponent<PanelScore>().InputNom.enabled = false;
            panel.GetComponent<PanelScore>().BoutonEnregistrer.image.enabled = false;
            panel.GetComponent<PanelScore>().BoutonEnregistrer.GetComponentInChildren<TMP_Text>().enabled = false;
            panel.GetComponent<PanelScore>().BoutonEnregistrer.interactable = false;
            panel.GetComponent<PanelScore>().TexteScore.text = score + "";
            panel.GetComponent<PanelScore>().InputNom.text = _tMeilleursJoueurs[i];
            if (i == _posScoreJoueur && i < 5)
            {
                _paneljoueur = panel;
                panel.GetComponent<Image>().color = _couleurGagnant;
                panel.GetComponent<PanelScore>().InputNom.enabled = true;
                // panel.GetComponent<PanelScore>().InputNom.transform.;
                panel.GetComponent<PanelScore>().InputNom.GetComponent<Image>().color = _couleurGagnant;
                panel.GetComponent<PanelScore>().BoutonEnregistrer.image.enabled = true;
                panel.GetComponent<PanelScore>().BoutonEnregistrer.GetComponentInChildren<TMP_Text>().enabled = true;
                panel.GetComponent<PanelScore>().BoutonEnregistrer.interactable = true;
            }
            _tPanelsMeilleursScores.Add(panel);
        }
        _tPanelsMeilleursScores.Sort((x, y) => int.Parse(y.GetComponent<PanelScore>().TexteScore.text).CompareTo(int.Parse(x.GetComponent<PanelScore>().TexteScore.text)));
        if (_tPanelsMeilleursScores.Count > 6) _tPanelsMeilleursScores.RemoveAt(6);
    }
    /// <summary>
    /// Fonction publique servant à enregistrer le top cinq des scores et leur noms, avec le nom (avec contraintes) et le score du joueur qui s'y trouve dans les données de sauvegarde.
    /// Coupe le nom du joueur à 3 lettres.
    /// </summary>
    public void Enregistrer()
    {
        if (_paneljoueur.GetComponentInChildren<TMP_InputField>().text == null || _paneljoueur.GetComponentInChildren<TMP_InputField>().text == "Toi") return;
        string nomJoueur = _paneljoueur.GetComponentInChildren<TMP_InputField>().text.Substring(0, Mathf.Clamp(_paneljoueur.GetComponentInChildren<TMP_InputField>().text.Length,0,12));
        _paneljoueur.GetComponentInChildren<TMP_InputField>().text = nomJoueur;
        _paneljoueur.GetComponentInChildren<TMP_InputField>().enabled = false;
        _paneljoueur.GetComponent<PanelScore>().InputNom.GetComponent<Image>().color = new(0,0,0,0);
        _tMeilleursJoueurs[_posScoreJoueur] = nomJoueur;
        List<string> tNoms = new();
        List<int> tScores = new();
        for (int i = 0; i < 5; i++)
        {
            tNoms.Add(_tMeilleursJoueurs[i]);
            tScores.Add(_tMeilleursScores[i]);
        }
        _donneesSauvegarde.EcrireFichier(tNoms, tScores);
        _boutonMenu.interactable = true;
        _paneljoueur.GetComponentInChildren<PanelScore>().BoutonEnregistrer.interactable = false;
        _paneljoueur.GetComponent<PanelScore>().BoutonEnregistrer.image.enabled = false;
        _paneljoueur.GetComponent<PanelScore>().BoutonEnregistrer.GetComponentInChildren<TMP_Text>().enabled = false;
    }
    /// <summary>
    /// Fonction permettant de placer les panels dans le bon parent en changeant la couleur des textes du dernier dans la liste pour afficher que l'on ne le garde pas.
    /// </summary>
    void PlacerPanels()
    {
        foreach (GameObject panel in _tPanelsMeilleursScores)
        {
            panel.transform.SetParent(_panelMeilleursScores.transform);
            if (_tPanelsMeilleursScores.Count > 5 && panel == _tPanelsMeilleursScores[5])
            {
                foreach (TextMeshProUGUI texte in panel.GetComponentsInChildren<TextMeshProUGUI>()) texte.color = new Color(.8f, .8f, .8f, .4f);
            }
        }
    }


}
