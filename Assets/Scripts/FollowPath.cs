using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPath : MonoBehaviour
{
    Transform goal; //Goal from A* algorithm
    float speed = 5.0f;          //Velocidad del tanque
    float accuracy = 1.0f;       //Distancia por debajo de la cual considero que he alcanzado el nodo
    float rotSpeed = 2.0f;       //Velocidad de rotacion del tanque
    public GameObject wpManager; //All the graph points and links
    GameObject[] wps;            //Nodos del grafo
    GameObject currentNode;      //El nodo mas cercano en cada momento
    int currentWP = 0;           //Indice a lo largo del camino que seguimos, no tiene que ver con el numero/posicion de cada WP
    Graph g;                     //Grafo

    // Start is called before the first frame update
    void Start()
    {
        //Inicializar wps, g y currentNode
        wps = GameObject.FindGameObjectsWithTag("wp");
        g = wpManager.GetComponent<GraphManager>().graph;

        if (wps.Length > 0)
        {
            currentNode = FindClosestWP();
        }
    }

 public void GoToHeli()
{
    Debug.Log("Helipad pulsado");
    currentWP = 0;
    currentNode = FindClosestWP();

    GameObject heliWP = GameObject.Find("WP004"); 
    if (heliWP != null)
    {
        bool found = g.AStar(currentNode, heliWP);
        Debug.Log("Path to heli found: " + found);
    }
}

  public void GoToRuin()
{
    Debug.Log("Ruins pulsado");
    currentWP = 0;
    currentNode = FindClosestWP();

    GameObject ruinWP = GameObject.Find("WP001"); 
    if (ruinWP != null)
    {
        bool found = g.AStar(currentNode, ruinWP);
        Debug.Log("Path to ruins found: " + found);
    }
}

    GameObject FindClosestWP()
    {
        GameObject closest = null;
        float dist = Mathf.Infinity;

        foreach (GameObject wp in wps)
        {
            float currentDist = Vector3.Distance(transform.position, wp.transform.position);
            if (currentDist < dist)
            {
                dist = currentDist;
                closest = wp;
            }
        }

        return closest;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //Testear si no hay un camino definido (empty path) o currentWP esta ya al final del camino
        if (g == null || g.getPathLength() == 0 || currentWP >= g.getPathLength())
        {
            g?.debugDraw();
            return;
        }

        //Guardamos en currentNode el nodo que tenemos mas cercano en este momento
        currentNode = FindClosestWP();

        //Si estamos suficientemente cerca al nodo currentWP, pasamos a buscar el siguiente
        GameObject pathPoint = g.getPathPoint(currentWP);
        if (Vector3.Distance(transform.position, pathPoint.transform.position) < accuracy)
        {
            currentWP++;
        }

        //Si aun no hemos llegado al final del camino, nos dirigimos al siguiente nodo
        if (currentWP < g.getPathLength())
        {
            //Guardamos en goal el nuevo nodo a visitar
            goal = g.getPathPoint(currentWP).transform;

            //Miramos hacia nuestro destino (goal)
            Vector3 lookAtGoal = new Vector3(goal.position.x, transform.position.y, goal.position.z);
            Quaternion targetRotation = Quaternion.LookRotation(lookAtGoal - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotSpeed);

            //Movemos el tanque
            transform.Translate(0, 0, speed * Time.deltaTime);
        }

        g.debugDraw();
    }
}