using UnityEngine;

public class Shoot : MonoBehaviour
{
    [SerializeField] private float lineSpeed = 10f;
    private LineRenderer _line;
    private bool _lineActive = false;
    [SerializeField] private GameObject prefab;
    [SerializeField] private float forceBuild = 20f;
    [SerializeField] private float maximumHoldTime = 5f;

    private float _pressTimer = 0f;
    private float _launchForce = 0f;
    public GameObject targetObject;
    public static float bullets = 8;

    private void Start()
    {
        _line = GetComponent<LineRenderer>();
        _line.SetPosition(1, Vector3.zero);
        bullets = 8;
        
    }

    private void Update()
    {
        HandleShot();
    }

    private void HandleShot()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _pressTimer = 0f;
            
            if (bullets <= 0)
            {
                _lineActive = false;
            }
            else
            {
                _lineActive = true;
                ComboSystem.ResetCombo();
            }
        }

        if (_lineActive)
        {
            if (_pressTimer < maximumHoldTime)
            {
                _pressTimer += Time.deltaTime;
            }

            _line.SetPosition(1, Vector3.right * _pressTimer * lineSpeed);
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {

            

            if (bullets <= 0)
            {
                
            }
            else
            {
                _launchForce = _pressTimer * forceBuild;

                GameObject ball = Instantiate(prefab);
                ball.transform.position = transform.position;
                ball.transform.rotation = transform.rotation;
                ball.GetComponent<Rigidbody2D>().AddForce(ball.transform.right * _launchForce, ForceMode2D.Impulse);

                _lineActive = false;
                _line.SetPosition(1, Vector3.zero);

                bullets--;
            }
        }
    }
}
