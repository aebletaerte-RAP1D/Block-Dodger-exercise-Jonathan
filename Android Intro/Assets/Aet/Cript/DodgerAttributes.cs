using UnityEngine;

[CreateAssetMenu(fileName = "NewScriptableObjectScript", menuName = "Scriptable Objects/NewScriptableObjectScript")]
public class DodgerAttributes : ScriptableObject
{
    public int DodgerMaxHealth = 3;
    public int DodgerCurrentHealth = 3;
    public int DodgerScore = 0;

    public int getCurrentHealth()
    {
        Debug.Log(DodgerCurrentHealth);
        return DodgerCurrentHealth;
    }

    public DodgerAttributes(int currMaxHealth, int currCurrentHealth, int currDodgerScore)
    {
        DodgerMaxHealth = currMaxHealth;
        DodgerCurrentHealth = currCurrentHealth;
        DodgerScore = currDodgerScore;
    }
}
