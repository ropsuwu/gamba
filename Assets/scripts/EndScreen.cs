using UnityEngine;

public class EndScreen : MonoBehaviour
{
    public TMPro.TextMeshProUGUI stats;

    public ParticleSystem confet;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        confet.Play();
        stats.text = $"You won: {GameManager.manager.coins} coins!";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
