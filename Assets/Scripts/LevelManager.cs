using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public string nextLevelName;
    public string previousLevelName;

    public void LoadNextLevel()
    {
        if (IsNextLevelDefined())
        {
            SceneManager.LoadScene(nextLevelName);
        }
        else
        {
            Debug.LogWarning("Next level is not defined.", gameObject);
        }
    }

    public void LoadPreviousLevel()
    {
        if (IsPreviousLevelDefined())
        {
            SceneManager.LoadScene(previousLevelName);
        }
        else
        {
            Debug.LogWarning("Previous level is not defined.", gameObject);
        }
    }

    public bool IsNextLevelDefined()
    {
        return !string.IsNullOrEmpty(nextLevelName);
    }
    
    public bool IsPreviousLevelDefined()
    {
        return !string.IsNullOrEmpty(previousLevelName);
    }

    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}