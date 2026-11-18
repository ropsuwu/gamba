using UnityEngine;
using System.Collections.Generic;


public class spin : MonoBehaviour
{
    float[] angles = {12.2f, 34.7f, 57.2f, 79.7f, 102.2f, 124.7f, 147.2f, 169.7f, 192.2f, 214.7f, 237.2f, 259.7f, 282.2f, 304.7f, 327.2f, 349.7f };
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyUp(KeyCode.Space))
        {
            Rotate();
        }
    }

    public void Rotate()
    {
        int index = Random.Range(0,angles.Length);
        float rangle = angles[index];
        transform.eulerAngles = new Vector3(rangle, 180, 0);
        
    }

    public enum PayoutType
    {
        Lose,
        OneLineBells,
        TwoLineBells,
        ThreeLineBells,
        FourLineBells,
        FiveLineBells,
        OneLineCherries,

    }

    public class GameManager
    {
        private Dictionary<PayoutType, float> PTO = new Dictionary<PayoutType, float>();

        public GameManager()
        {
            PTO[PayoutType.Lose] = 0.50f;
            PTO[PayoutType.OneLineBells] = 0.15f;
        }
    }

}
