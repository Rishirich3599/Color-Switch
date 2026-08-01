using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI score;
    [SerializeField] TextMeshProUGUI win;
    int startScore = 0;
    int Score;
    public float jumpforce = 10f;
    public Rigidbody2D rb;
    public string setcolor;
    public SpriteRenderer bl;

    public Color Cyan;
    public Color Yellow;
    public Color Pink;
    public Color Magenta;



    private void Start()
    {
        
        ballcolor();
    }
    void FixedUpdate()
    {
        if (Input.GetButtonDown("Jump") || Input.touchCount > 0)
        {
            rb.velocity = Vector2.up * jumpforce;
        }

        score.text =Score.ToString();


    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Win")
        {
            win.text = "YOU WON";
           
            Invoke("Restart", 5f);
        }
        if (col.tag == "Points")
        {
            scorer();
            Destroy(col.gameObject);
            
            return;
        }

        if (col.tag == "ColorChanger")
        {
            ballcolor();
            Destroy(col.gameObject);
            return;
        }
        if (col.tag != setcolor)
        {

            Restart();
        }
    }


    void ballcolor()
    {
        int index = Random.Range(0, 4);


        switch (index)
        {
            case 0:
                setcolor = "Cyan";
                bl.color = Cyan;
                break;

            case 1:
                setcolor = "Yellow";
                bl.color = Yellow;
                break;

            case 2:
                setcolor = "Pink";
                bl.color = Pink;
                break;

            case 3:
                setcolor = "Magenta";
                bl.color = Magenta;
                break;
        }






    }

    void scorer()
    {
        Score = startScore + 1;
        startScore = startScore +1;
        return;
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
}
