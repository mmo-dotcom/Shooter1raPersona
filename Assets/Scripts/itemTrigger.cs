using UnityEngine;

public class itemTrigger : MonoBehaviour
{
    public GameControllerItems gamecontroller;
    void Start()
    {
        gamecontroller = GameObject.FindGameObjectWithTag("GameControllerTag").GetComponent<GameControllerItems>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);

            gamecontroller.CollectItem();
        }
    }
}