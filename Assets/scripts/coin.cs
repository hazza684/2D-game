using Unity.VisualScripting;
using UnityEngine;

public class coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player") 
        {
            player player = collision.gameObject.GetComponent<player>();
            player.coins += 1;
            Destroy(gameObject);
        }

    }
}
