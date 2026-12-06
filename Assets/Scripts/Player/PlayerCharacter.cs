using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] AudioClip _levelUpSFX;
    public event Action OnLeveledUp = delegate { };
    public event Action<float, float> OnEXPGained = delegate { };
    [SerializeField] private WeaponData _startingWeaponData;
    [SerializeField] private WeaponData2 _bombWeaponData;
    public List<IUpgrade> ActivateUpgrades { get; private set; }
    //NOTE: we're resetting EXP to 0 every level up
    public float EXP { get; private set; } = 0;
    public int LVL { get; private set; } = 1;

    private float _expForNextLevelUp = 100;

    //tracking TOTAL exp in case we need it for something later
    private float _expTotal = 0;


    private GameController _gameController;
    

    private void Awake()
    {
        _gameController = FindAnyObjectByType<GameController>();
    }
    private void Start()
    {
        CreateWeapon(_startingWeaponData);
    }
    public void CreateWeapon(WeaponData weaponData)
    {
        // add WeaponSystem component
        WeaponSystem newWeaponSystem = gameObject.AddComponent<WeaponSystem>();
        // customize it
        newWeaponSystem.SetupWeapon(weaponData);
    }
    public void IncreaseEXP(float amount)
    {
        EXP += amount;
        Debug.Log("EXP Increase: " + EXP);
        OnEXPGained.Invoke(EXP, _expForNextLevelUp);

        //if we have enough exp to level up, do so
        if (EXP >= _expForNextLevelUp)
        {
            LevelUp();
        }
    }

    public void LevelUp()
    {
        //increase level
        LVL++;
        AudioSource audioSource = AudioHelper.PlayClip2D(_levelUpSFX, 1);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
        Debug.Log("Level up! " + LVL);
        //store overflow exp to next level
        float overflowEXP = EXP - _expForNextLevelUp;
        //store current EXP in total exp then reset
        _expTotal += _expForNextLevelUp;
        //wipe exp but add any overflow
        EXP = overflowEXP;
        //increase amount needed for next level
        //continues to increase each level up
        //ex. 100exp, 200exp, 300exp, etc.
        _expForNextLevelUp *= 1.5f;

        OnEXPGained?.Invoke(EXP, _expForNextLevelUp);
        OnLeveledUp?.Invoke();


        GetUpgrades();
    }

    private void GetUpgrades()
    {
        List<IUpgrade> upgradeChoices = _gameController.GetUpgradeChoices(3);
        foreach (IUpgrade upgrade in upgradeChoices)
        {
            Debug.Log("Choice: " + upgrade.ToString());
        }

        int randomIndex = UnityEngine.Random.Range(0, upgradeChoices.Count);
        IUpgrade newUpgrade = upgradeChoices[randomIndex];
        Debug.Log("Choice: " + newUpgrade.ToString());

        newUpgrade.Upgrade(this);
    }

    // Update is called once per frame
    void Update()
    {

    }    
}
