using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject _PausePanel;

    void OnEnable() => GameManagerEvent.PausePanelRequestedAction += SetPanelActive;
    void OnDisable() => GameManagerEvent.PausePanelRequestedAction -= SetPanelActive;

    private void SetPanelActive(bool isActive)
    {
        _PausePanel.SetActive(isActive);
    }
}
