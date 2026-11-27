using TMPro;
using UnityEngine;
/// <summary>
/// Classe qui controle l'affichage de messages au contact
/// Auteur du code: Vincent Chénier
/// Auteur des commentaires: Vincent Chénier
/// </summary>
public class Info : MonoBehaviour
{
    [SerializeField][Tooltip("Prefab utilisé pour faire apparaître le texte")] GameObject _prefabCanvasTuto; // Champ sérialisé pour le prefab à instancier
    GameObject _canvasTutoriel; // Champ du GameObject qui sera instancié
    [SerializeField][Tooltip("Message à faire apparaître")] string _message; // Champ sérialisé du message à afficher dans le prefab

    /// <summary>
    /// Fonction détectant l'entrée dans des collisions de type trigger
    /// </summary>
    /// <param name="collision"></param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Instancie le prefab et lui fait afficher un message
        if (collision.gameObject.CompareTag("Player"))
        {
            _canvasTutoriel = Instantiate(_prefabCanvasTuto, new Vector2(collision.transform.position.x, collision.transform.position.y + 2), Quaternion.identity);
            TextMeshProUGUI text = _canvasTutoriel.GetComponentInChildren<TextMeshProUGUI>();
            text.text = _message;
        }
    }
    /// <summary>
    /// Fonction détectant la sortie hors des collisions de type trigger
    /// </summary>
    /// <param name="collision"></param>
    void OnTriggerExit2D(Collider2D collision)
    {
        // Détruit l'objet instancié
        Destroy(_canvasTutoriel);
    }
}
