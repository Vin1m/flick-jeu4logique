using UnityEngine;
/// <summary>
/// Classe qui donne accès aux composants de vérification du sol.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class DetecteurSol : MonoBehaviour
{
    [SerializeField][Tooltip("Layermask avec lequel on vérifie le sol")] LayerMask _layerMask; // Layermask utilisé pour OverlapBox
    protected float _decalageColliderSaut = 1f; // Décalage vers le bas du OverlapBox pour la détection du sol
    protected Vector2 _tailleColliderSaut = new Vector2(0.5f, 0.3f); // Taille du OverlapBox pour la détection du sol
    protected bool _estAuSol = false; // Booléen qui déterminera quand on touche le sol

    /// <summary>
    /// Fonction qui utilise OverlapBox pour vérifier la collision avec le sol en interchangeant _estAuSol entre true et false
    /// </summary>
    protected void VerifierSol(Animator animator)
    {
        if (Physics2D.OverlapBox(new Vector2(transform.position.x, transform.position.y - _decalageColliderSaut), _tailleColliderSaut, 0, _layerMask)) _estAuSol = true; else _estAuSol = false;
        animator.SetBool("estAuSol",_estAuSol); //#tp4
    }
    
}
