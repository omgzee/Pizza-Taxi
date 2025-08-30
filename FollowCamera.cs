using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] GameObject FollowPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = FollowPlayer.transform.transform.position + new Vector3(0, 0, -10);
        
    }
}
