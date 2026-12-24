using Erikduss;
using Godot;
using System;

public partial class Assassin : BaseCharacter
{
    public override void _Ready()
    {
        if (GameManager.Instance.isMultiplayerMatch && !GameManager.Instance.isHostOfMultiplayerMatch)
        {
            base._Ready();
            return;
        }

        //Load Unit Stats

        UnitSettingsConfig loadedUnitSettings;

        //select the correct config file.
        switch (unitCreatedAge)
        {
            case Enums.Ages.AGE_01:
                loadedUnitSettings = GameSettingsLoader.Instance.unitSettingsManager.Age01_AssassinSettingsConfig;
                break;
            case Enums.Ages.AGE_02:
                loadedUnitSettings = GameSettingsLoader.Instance.unitSettingsManager.Age02_AssassinSettingsConfig;
                break;
            case Enums.Ages.AGE_03:
                loadedUnitSettings = GameSettingsLoader.Instance.unitSettingsManager.Age03_AssassinSettingsConfig;
                break;
            case Enums.Ages.AGE_04:
                throw new NotImplementedException();
                break;
            default:
                loadedUnitSettings = GameSettingsLoader.Instance.unitSettingsManager.Age01_AssassinSettingsConfig;
                break;
        }

        if (loadedUnitSettings.useCustomVariables)
        {
            loadDefaultValues = false;

            //Set the values
            currentHealth = loadedUnitSettings.unitHealth;
            maxHealth = loadedUnitSettings.unitHealth;

            unitArmor = loadedUnitSettings.unitArmour;
            unitAttackDamage = loadedUnitSettings.unitAttack;

            detectionRange = loadedUnitSettings.unitDetectionRange;
            movementSpeed = loadedUnitSettings.unitMovementSpeed;
        }

        unitType = Enums.UnitTypes.Assassin;

        base._Ready();
    }
}
