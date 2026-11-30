
using System.Collections.Generic;
using UnityEngine;

public class DictionaryTestSteven : MonoBehaviour
{
    Dictionary<int, int> dictionary = new Dictionary<int, int>();

    private void Start()
    {
        for (int i = 0; i < 1000000; i++)
        {
            int randomNum = UnityEngine.Random.Range(5, 16);

            if (!dictionary.ContainsKey(randomNum))
            {
                dictionary.Add(randomNum, 1);
            }
            else
            {
                dictionary[randomNum] += 1;
            }
        }
        
        foreach (var (key, value) in dictionary)
        {
            print($"{key}: {value}");
        }
        
        
    }

   
}
