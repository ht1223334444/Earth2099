using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] int currentEnergy;
    [SerializeField] int energyThreshold = 3;
    [SerializeField] GameObject boss;
    [SerializeField] bool bossCalled = false;
    [SerializeField] GameObject enemySpawner;

    [SerializeField] Image energyBar;

    [SerializeField] GameObject gameUI;

    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] GameObject pauseMenu;
    private void Start()
    {
        currentEnergy = 0;
        UpdateEnergyBar();
        boss.SetActive(false);

        MainMenu();
    }
    public void AddEnergy()
    {
        if (bossCalled) return;

        currentEnergy++;
        UpdateEnergyBar();
        if (currentEnergy >= energyThreshold)
        {
            CalledBoss();
        }
    }

    void CalledBoss()
    {
        boss.SetActive(true);
        bossCalled = true;
        enemySpawner.SetActive(false);
        gameUI.SetActive(false);
    }

    void UpdateEnergyBar()
    {
        if (energyBar != null)
        {
            float fillAmount = Mathf.Clamp01((float)currentEnergy / (float)energyThreshold);
            energyBar.fillAmount = fillAmount;
        }
    }

    void MainMenu()
    {
        mainMenu.SetActive(true);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        Time.timeScale = 0f;
    }

    public void OverMenu()
    {
        gameOverMenu.SetActive(true);
        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);
        Time.timeScale = 0f;
    }

    public void PauseMenu()
    {
        pauseMenu.SetActive(true);
        gameOverMenu.SetActive(false);
        mainMenu.SetActive(false);
        Time.timeScale = 0f;
    }
    public void StartGame()
    {
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        mainMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        mainMenu.SetActive(false);
        Time.timeScale = 1f;
    }
}
