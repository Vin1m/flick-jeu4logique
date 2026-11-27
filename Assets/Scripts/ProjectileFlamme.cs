using System.Collections;
using UnityEngine;
/// <summary>
/// Classe gérant le comportement des projectiles de flamme du personnage.
/// Les fait aller tout droit avec une vitesse.
/// Gestion simple de collision avec destruction.
/// Auteur du code : Vincent Chénier
/// Auteur des commentaires : Vincent Chénier
/// </summary>
public class ProjectileFlamme : MonoBehaviour
{
    [SerializeField][Tooltip("Vitesse horizontale du projectile")] float _vitesse = 1f;
    [SerializeField][Tooltip("Vitesse horizontale du projectile")] float _tempsAvantMort = 1f;

    Animator _anim;

    Vector2 _direction = new(0,0);
    public Vector2 Direction { get => _direction; set => _direction = value; }

    void Start()
    {
        _anim = GetComponent<Animator>();
        StartCoroutine(CoroutineDetruire());
    }

    void Update()
    {
        transform.Translate(_direction * _vitesse * Time.deltaTime);
    }

    /// <summary>
    /// Fonction appelant Detruire() si le projectile touche un mur.
    /// </summary>
    /// <param name="other">Collider2D touché par celui du projectile</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("TuilesBloc")) Detruire();
    }
    /// <summary>
    /// Coroutine détruisant le projectile avec un petit délai pour l'animation.
    /// </summary>
    /// <returns></returns>
    IEnumerator CoroutineDetruire()
    {
        if (_anim != null) _anim.SetTrigger("destruction");
        yield return new WaitForSeconds(_tempsAvantMort);
        Detruire();
    }
    /// <summary>
    /// Fonction publique détruisant l'objet.
    /// </summary>
    public void Detruire()
    {
        Destroy(gameObject);
    }
}
