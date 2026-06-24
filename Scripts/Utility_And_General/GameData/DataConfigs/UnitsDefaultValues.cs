using Godot;
using Godot.Collections;
using System;

namespace Erikduss
{
	public static class UnitsDefaultValues
	{
        //IMPORTANT: If adding a unit, modify Save funtion in the UnitsSettingsManager.cs to make sure they get saved correctly.
        //Also add to In_Game_HUD_Manager

        /*
         * HOW TO QUICKLY EDIT SELECTIONS HERE:
         * 1. Control + H to open find/replace.
         * 2. Select the region that you want to edit.
         * 3. Fill in the word to replace + what to replace it with.
         * 4. Press enter until all is replaced.
         */

        //DICTIONARY IS AT THE BOTTOM DUE TO LOADING/CREATING PRIORITY.

        #region Age 01

        #region Warrior
        public static UnitSettingsConfig Age01_Warrior = new UnitSettingsConfig()
        {
            unitCost = 10,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "WARRIOR",
            unitDescription = "WARRIOR_DESCRIPTION",
            unitHealth = 15,
            unitArmour = 15,
            unitAttack = 7,
            unitMovementSpeed = 50,
            unitDetectionRange = 30
        };
        #endregion

        #region Ranger
        public static UnitSettingsConfig Age01_Ranger = new UnitSettingsConfig()
        {
            unitCost = 10,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "RANGER",
            unitDescription = "RANGER_DESCRIPTION",
            unitHealth = 20,
            unitArmour = 10,
            unitAttack = 9,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Assassin
        public static UnitSettingsConfig Age01_Assassin = new UnitSettingsConfig()
        {
            unitCost = 5,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "ASSASSIN",
            unitDescription = "ASSASSIN_DESCRIPTION",
            unitHealth = 10,
            unitArmour = 10,
            unitAttack = 4,
            unitMovementSpeed = 75,
            unitDetectionRange = 30
        };
        #endregion

        #region Enforcer
        public static UnitSettingsConfig Age01_Enforcer = new UnitSettingsConfig()
        {
            unitCost = 4,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "ENFORCER",
            unitDescription = "ENFORCER_DESCRIPTION",
            unitHealth = 30,
            unitArmour = 20,
            unitAttack = 1,
            unitMovementSpeed = 60,
            unitDetectionRange = 30
        };
        #endregion

        #region Tank
        public static UnitSettingsConfig Age01_Tank = new UnitSettingsConfig()
        {
            unitCost = 10,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "TANK",
            unitDescription = "TANK_DESCRIPTION",
            unitHealth = 30,
            unitArmour = 30,
            unitAttack = 1,
            unitMovementSpeed = 35,
            unitDetectionRange = 30
        };
        #endregion

        #region MassHealer
        public static UnitSettingsConfig Age01_Mass_Healer = new UnitSettingsConfig()
        {
            unitCost = 20,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "MASSHEALER",
            unitDescription = "MASSHEALER_DESCRIPTION",
            unitHealth = 10,
            unitArmour = 10,
            unitAttack = 0,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Battlemage
        public static UnitSettingsConfig Age01_Battlemage = new UnitSettingsConfig()
        {
            unitCost = 15,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "BATTLEMAGE",
            unitDescription = "BATTLEMAGE_DESCRIPTION",
            unitHealth = 20,
            unitArmour = 10,
            unitAttack = 4,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Archdruid
        public static UnitSettingsConfig Age01_Archdruid = new UnitSettingsConfig()
        {
            unitCost = 75,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "ARCHDRUID",
            unitDescription = "ARCHDRUID_DESCRIPTION",
            unitHealth = 50,
            unitArmour = 50,
            unitAttack = 15,
            unitMovementSpeed = 50,
            unitDetectionRange = 150
        };
        #endregion

        #region Shaman
        public static UnitSettingsConfig Age01_Shaman = new UnitSettingsConfig()
        {
            unitCost = 8,
            unitAvailableInAge = Enums.Ages.AGE_01,
            unitName = "SHAMAN",
            unitDescription = "SHAMAN_DESCRIPTION",
            unitHealth = 20,
            unitArmour = 10,
            unitAttack = 6,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #endregion

        #region Age 02

        #region Warrior
        public static UnitSettingsConfig Age02_Warrior = new UnitSettingsConfig()
        {
            unitCost = 15,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "WARRIOR",
            unitDescription = "WARRIOR_DESCRIPTION",
            unitHealth = 20,
            unitArmour = 20,
            unitAttack = 9,
            unitMovementSpeed = 50,
            unitDetectionRange = 30
        };
        #endregion

        #region Ranger
        public static UnitSettingsConfig Age02_Ranger = new UnitSettingsConfig()
        {
            unitCost = 15,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "RANGER",
            unitDescription = "RANGER_DESCRIPTION",
            unitHealth = 25,
            unitArmour = 15,
            unitAttack = 11,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Assassin
        public static UnitSettingsConfig Age02_Assassin = new UnitSettingsConfig()
        {
            unitCost = 8,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "ASSASSIN",
            unitDescription = "ASSASSIN_DESCRIPTION",
            unitHealth = 15,
            unitArmour = 15,
            unitAttack = 6,
            unitMovementSpeed = 75,
            unitDetectionRange = 30
        };
        #endregion

        #region Enforcer
        public static UnitSettingsConfig Age02_Enforcer = new UnitSettingsConfig()
        {
            unitCost = 7,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "ENFORCER",
            unitDescription = "ENFORCER_DESCRIPTION",
            unitHealth = 35,
            unitArmour = 25,
            unitAttack = 2,
            unitMovementSpeed = 60,
            unitDetectionRange = 30
        };
        #endregion

        #region Tank
        public static UnitSettingsConfig Age02_Tank = new UnitSettingsConfig()
        {
            unitCost = 15,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "TANK",
            unitDescription = "TANK_DESCRIPTION",
            unitHealth = 35,
            unitArmour = 35,
            unitAttack = 2,
            unitMovementSpeed = 35,
            unitDetectionRange = 30
        };
        #endregion

        #region MassHealer
        public static UnitSettingsConfig Age02_Mass_Healer = new UnitSettingsConfig()
        {
            unitCost = 25,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "MASSHEALER",
            unitDescription = "MASSHEALER_DESCRIPTION",
            unitHealth = 15,
            unitArmour = 15,
            unitAttack = 0,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Battlemage
        public static UnitSettingsConfig Age02_Battlemage = new UnitSettingsConfig()
        {
            unitCost = 20,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "BATTLEMAGE",
            unitDescription = "BATTLEMAGE_DESCRIPTION",
            unitHealth = 25,
            unitArmour = 15,
            unitAttack = 7,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Archdruid
        public static UnitSettingsConfig Age02_Archdruid = new UnitSettingsConfig()
        {
            unitCost = 100,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "ARCHDRUID",
            unitDescription = "ARCHDRUID_DESCRIPTION",
            unitHealth = 60,
            unitArmour = 60,
            unitAttack = 18,
            unitMovementSpeed = 50,
            unitDetectionRange = 150
        };
        #endregion

        #region Shaman
        public static UnitSettingsConfig Age02_Shaman = new UnitSettingsConfig()
        {
            unitCost = 12,
            unitAvailableInAge = Enums.Ages.AGE_02,
            unitName = "SHAMAN",
            unitDescription = "SHAMAN_DESCRIPTION",
            unitHealth = 25,
            unitArmour = 15,
            unitAttack = 8,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #endregion

        #region Age 02

        #region Warrior
        public static UnitSettingsConfig Age03_Warrior = new UnitSettingsConfig()
        {
            unitCost = 20,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "WARRIOR",
            unitDescription = "WARRIOR_DESCRIPTION",
            unitHealth = 25,
            unitArmour = 25,
            unitAttack = 11,
            unitMovementSpeed = 50,
            unitDetectionRange = 30
        };
        #endregion

        #region Ranger
        public static UnitSettingsConfig Age03_Ranger = new UnitSettingsConfig()
        {
            unitCost = 20,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "RANGER",
            unitDescription = "RANGER_DESCRIPTION",
            unitHealth = 30,
            unitArmour = 20,
            unitAttack = 13,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Assassin
        public static UnitSettingsConfig Age03_Assassin = new UnitSettingsConfig()
        {
            unitCost = 11,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "ASSASSIN",
            unitDescription = "ASSASSIN_DESCRIPTION",
            unitHealth = 20,
            unitArmour = 20,
            unitAttack = 8,
            unitMovementSpeed = 75,
            unitDetectionRange = 30
        };
        #endregion

        #region Enforcer
        public static UnitSettingsConfig Age03_Enforcer = new UnitSettingsConfig()
        {
            unitCost = 10,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "ENFORCER",
            unitDescription = "ENFORCER_DESCRIPTION",
            unitHealth = 40,
            unitArmour = 30,
            unitAttack = 3,
            unitMovementSpeed = 60,
            unitDetectionRange = 30
        };
        #endregion

        #region Tank
        public static UnitSettingsConfig Age03_Tank = new UnitSettingsConfig()
        {
            unitCost = 20,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "TANK",
            unitDescription = "TANK_DESCRIPTION",
            unitHealth = 40,
            unitArmour = 40,
            unitAttack = 3,
            unitMovementSpeed = 35,
            unitDetectionRange = 30
        };
        #endregion

        #region MassHealer
        public static UnitSettingsConfig Age03_Mass_Healer = new UnitSettingsConfig()
        {
            unitCost = 30,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "MASSHEALER",
            unitDescription = "MASSHEALER_DESCRIPTION",
            unitHealth = 20,
            unitArmour = 20,
            unitAttack = 0,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Battlemage
        public static UnitSettingsConfig Age03_Battlemage = new UnitSettingsConfig()
        {
            unitCost = 25,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "BATTLEMAGE",
            unitDescription = "BATTLEMAGE_DESCRIPTION",
            unitHealth = 30,
            unitArmour = 20,
            unitAttack = 10,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #region Archdruid
        public static UnitSettingsConfig Age03_Archdruid = new UnitSettingsConfig()
        {
            unitCost = 125,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "ARCHDRUID",
            unitDescription = "ARCHDRUID_DESCRIPTION",
            unitHealth = 70,
            unitArmour = 70,
            unitAttack = 21,
            unitMovementSpeed = 50,
            unitDetectionRange = 150
        };
        #endregion

        #region Shaman
        public static UnitSettingsConfig Age03_Shaman = new UnitSettingsConfig()
        {
            unitCost = 16,
            unitAvailableInAge = Enums.Ages.AGE_03,
            unitName = "SHAMAN",
            unitDescription = "SHAMAN_DESCRIPTION",
            unitHealth = 30,
            unitArmour = 20,
            unitAttack = 10,
            unitMovementSpeed = 50,
            unitDetectionRange = 130
        };
        #endregion

        #endregion

        public static Dictionary<string, UnitSettingsConfig> defaultUnitValuesDictionary = new Dictionary<string, UnitSettingsConfig>()
        {
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Warrior.ToString()), Age01_Warrior},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Ranger.ToString()), Age01_Ranger},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Assassin.ToString()), Age01_Assassin},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Enforcer.ToString()), Age01_Enforcer},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Tank.ToString()), Age01_Tank},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Mass_Healer.ToString()), Age01_Mass_Healer},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Battlemage.ToString()), Age01_Battlemage},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Archdruid.ToString()), Age01_Archdruid},
            { (Enums.Ages.AGE_01.ToString() + "_" + Enums.UnitTypes.Shaman.ToString()), Age01_Shaman},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Warrior.ToString()), Age02_Warrior},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Ranger.ToString()), Age02_Ranger},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Assassin.ToString()), Age02_Assassin},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Enforcer.ToString()), Age02_Enforcer},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Tank.ToString()), Age02_Tank},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Mass_Healer.ToString()), Age02_Mass_Healer},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Battlemage.ToString()), Age02_Battlemage},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Archdruid.ToString()), Age02_Archdruid},
            { (Enums.Ages.AGE_02.ToString() + "_" + Enums.UnitTypes.Shaman.ToString()), Age02_Shaman},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Warrior.ToString()), Age03_Warrior},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Ranger.ToString()), Age03_Ranger},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Assassin.ToString()), Age03_Assassin},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Enforcer.ToString()), Age03_Enforcer},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Tank.ToString()), Age03_Tank},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Mass_Healer.ToString()), Age03_Mass_Healer},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Battlemage.ToString()), Age03_Battlemage},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Archdruid.ToString()), Age03_Archdruid},
            { (Enums.Ages.AGE_03.ToString() + "_" + Enums.UnitTypes.Shaman.ToString()), Age03_Shaman},
        };
    }
}
