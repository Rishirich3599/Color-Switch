using UnityEngine;

public class colorchange1 : MonoBehaviour
{
    public SpriteRenderer colch;
    

    public Color ch1;
    public Color ch2;
    
    private void FixedUpdate()
    {
        int index = Random.Range(0, 2);


        switch (index)
        {
            case 0:
                
                colch.color = ch1;
                break;

            case 1:
                
                colch.color = ch2;
                break;

           
        }
    }


}
