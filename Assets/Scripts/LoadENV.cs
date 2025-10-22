using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadENV : MonoBehaviour
{
    private void Awake()
    {
        SceneManager.LoadScene("Demo_Scene", LoadSceneMode.Additive);
    }
}
