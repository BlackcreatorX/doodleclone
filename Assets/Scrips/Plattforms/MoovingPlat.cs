using UnityEngine;

public class MoovingPlat : MonoBehaviour
{
     [SerializeField] float speed = 2f;
        //Limites tanto izquierdo como derecho en el eje x es decir hasta donde se movera la plataforma
    [SerializeField ] private float leftBorder = -2f;
    [SerializeField ] private float rightBorder = 2f;
    [SerializeField] private float MidlePoint ;
    float leftLimit;
    float rightLimit;
    int direction;

        void Start()
    {
        MidlePoint = (leftBorder + rightBorder)/2 ;
    }

        void OnEnable()
        {
        DefineMovement();
      
        }


    void Update()
    {
        PlatMovement();
        
    }

 void DefineMovement()
    {
      float x = transform.position.x;

        if (x < 0f)
        {
            leftLimit = leftBorder;
            rightLimit = MidlePoint;
        }
        else
        {
            leftLimit = MidlePoint;
            rightLimit = rightBorder;
        }

        // Dirección inicial según dónde aparece
        direction = (x < (leftLimit + rightLimit) * 0.5f) ? 1 : -1;
        

    }
void PlatMovement()
    {
      transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        if (transform.position.x >= rightLimit)
        {
            transform.position = new Vector2(rightLimit, transform.position.y);
            direction = -1;
        }
        else if (transform.position.x <= leftLimit)
        {
            transform.position = new Vector2(leftLimit, transform.position.y);
            direction = 1;
        }  
    }
    

}
