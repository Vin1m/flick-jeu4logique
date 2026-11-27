using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// Petite classe contenant une fonction utilitaire de changement de scène
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class ChangementScene : MonoBehaviour
{
    [SerializeField][Tooltip("Données du niveau")] SONiveau _donnees;

    /// <summary>
    /// Fonction servant à changer la scène en cours
    /// Assure une réinitialisation des améliorations du personnage entre les scènes.
    /// </summary>
    /// <param name="nomScene">Nom de la scène que l'on veut se rendre</param>
    public void ChangerScene(string nomScene)
    {
        Perso.EnleverAmeliorationsDuNiveau();
        SceneManager.LoadScene(nomScene);
    }
    /// <summary>
    /// Fonction publique jouant le son du bouton dans le Gestionnaire Audio s'il existe.
    /// Permet de jouer le son lors du clic du bouton.
    /// </summary>
    /// <param name="sonBouton">Le son que le bouton jouera</param>
    public void JouerSonBouton(AudioClip sonBouton) //#synthese
    {
        if (GestAudio.Instance != null) GestAudio.Instance.JouerSon(sonBouton);
    }
    /// <summary>
    /// Fonction publique permettant de quitter le tutoriel en réinitialisant les données du niveau.
    /// </summary>
    public void QuitterTutoriel() //#synthese
    {
        ReinitialiserDonnees();
        ChangerScene("Menu");
    }
    /// <summary>
    /// Fonction publique qui réinitialise les données du niveau.
    /// </summary>
    public void ReinitialiserDonnees() //#synthese
    {
        _donnees.ReinitialiserNiveau();
    }
}
