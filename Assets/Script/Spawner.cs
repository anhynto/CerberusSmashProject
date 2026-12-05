using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateEnnemys : MonoBehaviour
{

    public GameObject[] zombies;
    //private int cptEnnemy = 0;

    public Transform[] destinationsPoints;

    public float decalageMinimum = 0.5f; // décalage aléatoire minimum (secondes)
    public float decalageMaximum = 3f; // décalage aléatoire maximum (secondes)

    private float dernierSpawnTime = 0.0f; // temps réel du dernier spawn
    private float dernierAjustementTime = 0.0f; // temps réel du dernier ajustement de délai
    public float delaiActuel = 6f; // délai actuel qui diminue progressivement
    private const float INTERVALLE_DIMINUTION = 40.0f; // diminue toutes les 40 secondes
    private const float DECREMENTATION = 0.05f; // diminue de 0.05 seconde
    private const float DELAI_MINIMUM = 0.1f; // délai minimum possible

    // Start is called before the first frame update
    void Start()
    {
        float tempsActuel = Time.realtimeSinceStartup;
        // Génère un décalage aléatoire dans l'intervalle spécifié
        float decalageAleatoire = Random.Range(decalageMinimum, decalageMaximum);
        // Applique le décalage : le premier spawn se fera après decalageAleatoire secondes
        dernierSpawnTime = tempsActuel - (delaiActuel - decalageAleatoire);
        dernierAjustementTime = tempsActuel;
    }

    // Update is called once per frame
    void Update()
    {
        float tempsActuel = Time.realtimeSinceStartup;

        // Diminue le délai de 0.1 seconde toutes les 30 secondes (temps réel)
        if (tempsActuel - dernierAjustementTime >= INTERVALLE_DIMINUTION)
        {
            delaiActuel = Mathf.Max(delaiActuel - DECREMENTATION, DELAI_MINIMUM);
            dernierAjustementTime = tempsActuel;
        }

        // Spawn si le délai actuel s'est écoulé (temps réel)
        if (tempsActuel - dernierSpawnTime >= delaiActuel)
        {

            //on détermine une zombie aléatoire parmi les zombies disponibles
            int indexZombie = Random.Range(0, zombies.Length);

            //on instancie un ennemi à la position du spawner
            GameObject zombie = Instantiate(zombies[indexZombie], this.transform.position, this.transform.rotation);

            //on détermine une destination aléatoire parmi les points de destination
            int indexDestination = Random.Range(0, destinationsPoints.Length);

            //on donne la destination à l'ennemi pour qu'il se déplace vers elle
            zombie.GetComponent<NavMeshMouvement>().SetDestination(destinationsPoints[indexDestination].position);

            dernierSpawnTime = tempsActuel;
        }
    }
}
