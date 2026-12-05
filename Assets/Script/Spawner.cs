using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateEnnemys : MonoBehaviour
{

    public GameObject[] zombies;
    //private int cptEnnemy = 0;

    public Transform[] destinationsPoints;

    private float decalageMinimum = 0.5f; // décalage aléatoire minimum au démarrage (secondes)
    private float decalageMaximum = 2f; // décalage aléatoire maximum au démarrage (secondes)

    private float delaiSpawnMinimum = 1f; // délai minimum entre deux spawns (secondes)
    private float delaiSpawnMaximum = 5f; // délai maximum entre deux spawns (secondes)

    private float vitesseInitiale = 1.2f; // vitesse initiale des PNJ
    private float vitesseMaximale = 10f; // vitesse maximale des PNJ
    private float facteurProgressionVitesse = 0.0250f; // facteur de progression (courbe progressive)

    private float dernierSpawnTime = 0.0f; // temps réel du dernier spawn
    private float tempsDebut = 0.0f; // temps réel de démarrage du spawner
    private float delaiSpawnActuel = 0.0f; // délai actuel entre 2 spawns (variable)

    // Start is called before the first frame update
    void Start()
    {
        float tempsActuel = Time.realtimeSinceStartup;
        tempsDebut = tempsActuel; // Enregistre le temps de démarrage

        // Génère un décalage aléatoire dans l'intervalle spécifié
        float decalageAleatoire = Random.Range(decalageMinimum, decalageMaximum);
        // Génère le premier délai de spawn aléatoire
        delaiSpawnActuel = Random.Range(delaiSpawnMinimum, delaiSpawnMaximum);
        // Applique le décalage : le premier spawn se fera après decalageAleatoire secondes
        dernierSpawnTime = tempsActuel - (delaiSpawnActuel - decalageAleatoire);
    }

    // Update is called once per frame
    void Update()
    {
        float tempsActuel = Time.realtimeSinceStartup;

        // Calcule la vitesse actuelle avec une courbe progressive (logarithmique)
        float tempsEcoule = tempsActuel - tempsDebut;
        // Utilise une courbe logarithmique pour une progression lente mais progressive
        float vitesseActuelle = Mathf.Min(
            vitesseInitiale + Mathf.Log(tempsEcoule + 1) * facteurProgressionVitesse,
            vitesseMaximale
        );

        // Spawn si le délai actuel s'est écoulé (temps réel)
        if (tempsActuel - dernierSpawnTime >= delaiSpawnActuel)
        {
            //on détermine une zombie aléatoire parmi les zombies disponibles
            int indexZombie = Random.Range(0, zombies.Length);

            //on instancie un ennemi à la position du spawner
            GameObject zombie = Instantiate(zombies[indexZombie], this.transform.position, this.transform.rotation);

            //on définit la vitesse du zombie instancié (elle restera constante)
            zombie.GetComponent<NavMeshMouvement>().SetSpeed(vitesseActuelle);

            //on détermine une destination aléatoire parmi les points de destination
            int indexDestination = Random.Range(0, destinationsPoints.Length);

            //on donne la destination à l'ennemi pour qu'il se déplace vers elle
            zombie.GetComponent<NavMeshMouvement>().SetDestination(destinationsPoints[indexDestination].position);

            // Génère un nouveau délai aléatoire pour le prochain spawn
            delaiSpawnActuel = Random.Range(delaiSpawnMinimum, delaiSpawnMaximum);
            dernierSpawnTime = tempsActuel;
        }
    }
}
