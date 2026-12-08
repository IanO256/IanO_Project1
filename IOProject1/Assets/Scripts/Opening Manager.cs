using UnityEngine;

public class OpeningManager : MonoBehaviour
{

    public GameObject targetObject; 
    public float delay = 5f;

    private float timer = 0f;
    private bool hasActivated = true;

    void Update()
    {
        
        if (hasActivated == false || targetObject == null) return;

        
        timer += Time.deltaTime;

        if (timer >= delay)
        {
            targetObject.SetActive(false);
            hasActivated = false;
        }
    }
}
