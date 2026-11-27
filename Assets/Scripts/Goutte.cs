using UnityEngine;
/// <summary>
/// Classe qui controle le comportement du prefab de goutte d'eau (instancié par le piège).
/// Vérifie le contact avec le joueur et lui fait du dégat si tel est le cas.
/// Se détruit lorsqu'elle touche une surface en tombant.
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Goutte : ObjetInteractif
{
    [SerializeField][Tooltip("Vitesse de descente de la goutte")] float _vitesse = 5; // Vitesse sérialisée avec laquelle la goutte tombera
    [SerializeField][Tooltip("Dégat que la goutte fait au joueur (sur 100)")] float _degatGoutte = 30; //#tp3
    Rigidbody2D _rb; // Rigidbody2D de la goutte
    void Start()
    {
        // Lien avec le RigidBody2D de la goutte
        _rb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        // La vélocité verticale de la goutte est toujours égale au négatif de la vitesse...
        _rb.linearVelocityY = -_vitesse;
        // Vitesse qui elle même augmente avec le temps pour simuler un effet de gravité comme lorsqu'une goutte tombe
        _vitesse += 0.3f;
    }

    /// <summary>
    /// Fonction qui gère les collisions entre le Collider2D de l'objet et tous les autres dans le projet
    /// </summary>
    /// <param name="collision">Collision appartenant à l'objet touché</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player") collision.gameObject.GetComponent<Perso>().ToucherGoutte(Mathf.Clamp(_degatGoutte, 0, 100)); //#tp3
        if (!(collision.gameObject.tag == "Objet")) //#tp3
        {
            StartCoroutine(CoroutineDetruire()); //#tp3
        }
    }
}
