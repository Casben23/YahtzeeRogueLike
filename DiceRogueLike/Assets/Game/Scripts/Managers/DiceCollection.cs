using UnityEngine;
using System.Collections.Generic;

public class DiceCollection : MonoBehaviour
{
    public static DiceCollection Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    List<DiceController> m_ActiveDice = new List<DiceController>();

    public void SetupStarterDice(GameModeSO InGameMode)
    {
        foreach (GameObject diceObject in InGameMode.StarterDice)
        {
            GameObject newDice = Instantiate(diceObject, Vector3.zero, Quaternion.identity);

            DiceController newDiceController = newDice.GetComponent<DiceController>();
            if (!newDiceController)
            {
                Debug.LogError("DiceCollection SetupFailed: Starter Dice Has No DiceController");
                return;
            }

            m_ActiveDice.Add(newDiceController);
        }
    }

    public List<DiceController> GetActiveDice()
    {
        return m_ActiveDice;
    }

    public List<DiceController> GetActiveDiceInHand()
    {
        List<DiceController> resultList = new List<DiceController>();

        foreach (DiceController dice in m_ActiveDice)
        {
            if(dice.GetDiceStatus() == DiceStatus.InHand)
            {
                resultList.Add(dice);
            }
        }

        return resultList;
    }

    public List<DiceController> GetActiveDiceOnBoard()
    {
        List<DiceController> resultList = new List<DiceController>();

        foreach (DiceController dice in m_ActiveDice)
        {
            if (dice.GetDiceStatus() == DiceStatus.Settled)
            {
                resultList.Add(dice);
            }
        }

        return resultList;
    }

    public void RegisterNewDice(DiceController InNewDice)
    {
        m_ActiveDice.Add(InNewDice);
    }

    public List<DiceController> GetSelectedDice()
    {
        List<DiceController> selectedDice = new List<DiceController>();
        foreach (DiceController controller in m_ActiveDice)
        {
            if(controller.IsSelected())
                selectedDice.Add(controller);
        }

        return selectedDice;
    }

    public List<DiceController> GetSelectedDiceInPlay()
    {
        List<DiceController> selectedDiceInPlay = new List<DiceController>();
        foreach (DiceController controller in m_ActiveDice)
        {
            if (controller.IsSelected() && controller.GetDiceStatus() == DiceStatus.Settled)
                selectedDiceInPlay.Add(controller);
        }

        return selectedDiceInPlay;
    }

    public bool IsAnyDiceSelected()
    {
        return GetSelectedDice().Count > 0;
    }
}
