using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Runtime.InteropServices;
/// <summary>
/// Scriptable object contenant les informations et les fonctions requises pour sauvegarder dans les scores et leurs noms dans un ficher .tim.
/// Compatible avec WebGL.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
[CreateAssetMenu(menuName = "TIM/Sauvegarde", fileName = "Sauvegarde")]
public class SOSauvegarde : ScriptableObject
{
    [SerializeField][Tooltip("Liste des noms qui seront sauvegardés")] List<string> _tMeilleursJoueurs = new List<string> {"Vincent", "Kris", "Bob", "Florence", "Alexis"};
    public List<string> TMeilleursJoueurs { get => _tMeilleursJoueurs; set => _tMeilleursJoueurs = value; }

    [SerializeField][Tooltip("Liste des scores qui seront sauvegardés")] List<int> _tMeilleursScores = new List<int> {5000, 4000, 3000, 2000, 1000};
    public List<int> TMeilleursScores { get => _tMeilleursScores; set => _tMeilleursScores = value; }

    [DllImport("__Internal")]
    private static extern void SynchroniserWebGL();

    [SerializeField][Tooltip("Nom du fichier (avec extension) dans lequel on va sauvegarder les données")] string _fichier = "sauvegarde.tim";

    /// <summary>
    /// Fonction publique servant à lire le fichier de sauvegarde pour écraser ce Scriptable Object avec ses données.
    /// Fonctionne également dans le Unity Editor.
    /// </summary>
    public void LireFichier()
    {
        string cheminEtFichier = Application.persistentDataPath + "/" + _fichier;
        if (File.Exists(cheminEtFichier))
        {
            string contenu = File.ReadAllText(cheminEtFichier);
            JsonUtility.FromJsonOverwrite(contenu, this);
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();
#endif
        }
        else Debug.Log("Fichier n'exise pas: " + cheminEtFichier);
    }
    /// <summary>
    /// Fonction publique servant à écrire les données du Scriptable Object dans le fichier de sauvegarde.
    /// A besoin des deux listes à sauvegarder.
    /// </summary>
    /// <param name="tNoms">Liste des noms à sauvegarder</param>
    /// <param name="tScores">Liste des scores à sauvegarder</param>
    public void EcrireFichier(List<string> tNoms, List<int> tScores)
    {
        string cheminEtFichier = Application.persistentDataPath + "/" + _fichier;
        _tMeilleursJoueurs = new List<string>(tNoms);
        _tMeilleursScores = new List<int>(tScores);
        string contenu = JsonUtility.ToJson(this);
        File.WriteAllText(cheminEtFichier, contenu);
        Debug.Log("Fichier écrit: " + cheminEtFichier);

        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            Debug.Log("On est sur le web!");
            SynchroniserWebGL();
        }
    }
}