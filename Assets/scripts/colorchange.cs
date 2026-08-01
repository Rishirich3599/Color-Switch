using UnityEngine;

public class colorchange : MonoBehaviour
{
    public SpriteRenderer colch;
    

    public Color ch1;
    public Color ch2;
    public Color ch3;
    public Color ch4;
    private void FixedUpdate()
    {
        int index = Random.Range(0, 4);


        switch (index)
        {
            case 0:
                
                colch.color = ch1;
                break;

            case 1:
                
                colch.color = ch2;
                break;

            case 2:
                
                colch.color = ch3;
                break;

            case 3:
                
                colch.color = ch4;
                break;
        }
    }
}
