using UnityEngine;
using System.Collections;

public class DeletePrefs : MonoBehaviour
{
    [SerializeField] private PanelManager pm;

    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private float notificationDuration = 3f;

    //Debug:
    [SerializeField] private string[] keysToCheck;

    public void DeletePlayerData()
    {
        //PlayerPrefs.DeleteKey("");
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        GameManager.Instance.ResetCoins();

        StartCoroutine(NotificationRoutine());

        //VerifyPlayerPrefs();
    }

    private IEnumerator NotificationRoutine()
    {
        notificationPanel.SetActive(true);

        yield return new WaitForSecondsRealtime(
            notificationDuration
        );

        notificationPanel.SetActive(false);
        //notificationCoroutine = null;

        yield return new WaitForSeconds(2);

        pm.ClosePanel();
    }

    /*public void VerifyPlayerPrefs()
    {
        foreach (string key in keysToCheck)
        {
            if (PlayerPrefs.HasKey(key))
            {
                Debug.LogWarning(key + " ainda está salva!");
            }
            else
            {
                Debug.Log(key + " não está salva.");
            }
        }
    }*/
}
