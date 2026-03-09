using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DiceRollManager : MonoBehaviour
{
    public static DiceRollManager Instance { get; private set; }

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

    [SerializeField] private Transform m_RollTransform;
    [SerializeField] private float m_TorqueForce = 50f;

    public void RollDice()
    {
        List<DiceController> activeDice = DiceCollection.Instance.GetActiveDice();

        foreach (DiceController dice in activeDice)
        {
            if (!dice.IsSelected())
                continue;

            Rigidbody diceRb = dice.GetComponent<Rigidbody>();
            if (!diceRb)
                continue;

            dice.transform.parent = null;
            dice.transform.localScale = Vector3.one;
            dice.transform.position = m_RollTransform.position + new Vector3(Random.Range(-3,3),0, Random.Range(-3, 3));
            dice.transform.rotation = Random.rotation;
            diceRb.isKinematic = false;

            // Reset any existing motion
            diceRb.linearVelocity = Vector3.zero;
            diceRb.angularVelocity = Vector3.zero;

            Vector3 randomDirection = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;

            float forceStrength = Random.Range(80f, 120f); 
            diceRb.AddForce(randomDirection * forceStrength, ForceMode.Impulse);

            Vector3 randomTorque = new Vector3(
                    Random.Range(-4f, 4f),
                    Random.Range(-4f, 4f),
                    Random.Range(-4f, 4f)
                ) * m_TorqueForce;

            diceRb.AddTorque(randomTorque, ForceMode.Impulse);

            dice.SetIsSelected(false);
            dice.SetDiceStatus(DiceStatus.Rolling);
        }
    }
}
