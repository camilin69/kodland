using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform rifleStart;
    [SerializeField] private Text HpText;
    [SerializeField] private Text enemiesText;
    [SerializeField] private GameObject GameOver;
    [SerializeField] private GameObject Victory;
    
    [Header("Configuración")]
    [SerializeField] private float health = 100f;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int totalEnemies = 3;
    
    private int enemiesDestroyed = 0;
    private bool isGameEnded = false;
    
    // Referencias a componentes
    private PlayerMovement playerMovement;
    private PlayerLook playerLook;

    void Start()
    {
        ChangeHealth(100);
        UpdateEnemiesText();
        
        // Obtener referencias
        playerMovement = GetComponent<PlayerMovement>();
        playerLook = GetComponent<PlayerLook>();
        
        // Bloquear cursor al inicio
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (isGameEnded) return;

        // Disparar con clic izquierdo
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }
    
    void Shoot()
    {
        if (bullet != null && rifleStart != null)
        {
            GameObject buf = Instantiate(bullet, rifleStart.position, transform.rotation);
            Bullet bulletScript = buf.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.SetDirection(transform.forward);
                bulletScript.SetShooter(gameObject);
            }
        }
    }
    
    public void EnemyDestroyed()
    {
        enemiesDestroyed++;
        UpdateEnemiesText();
        
        // Verificar si todos los enemigos han sido destruidos
        if (enemiesDestroyed >= totalEnemies)
        {
            Win();
        }
    }
    
    void UpdateEnemiesText()
    {
        if (enemiesText != null)
        {
            enemiesText.text = $"Enemigos: {enemiesDestroyed}/{totalEnemies}";
        }
    }
    
    public void ChangeHealth(float hp)
    {
        if (isGameEnded) return;
        
        health += hp;
        health = Mathf.Clamp(health, 0, maxHealth);
        
        if (HpText != null)
        {
            HpText.text = health.ToString("F0");
        }
        
        if (health <= 0)
        {
            Lost();
        }
    }
    
    public void Win()
    {
        if (isGameEnded) return;
        
        isGameEnded = true;
        if (Victory != null)
            Victory.SetActive(true);
            
        EndGame();
    }
    
    public void Lost()
    {
        if (isGameEnded) return;
        
        isGameEnded = true;
        if (GameOver != null)
            GameOver.SetActive(true);
            
        EndGame();
    }
    
    void EndGame()
    {
        // Desactivar control del jugador
        if (playerLook != null)
            playerLook.enabled = false;
        
        if (playerMovement != null)
            playerMovement.enabled = false;
        
        // Liberar cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}