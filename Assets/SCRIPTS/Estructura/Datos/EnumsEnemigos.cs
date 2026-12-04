
// PlayerEnums

public enum CharacterType
{
    Clockborg,
    Clocksiniester,
    Birdbot
}

public enum ActualCharacter 
{
    ActualClockborg,
    ActualClocksiniester,
    ActualBirdbot,
}


// enemyEnums

public enum RecoveryType
{
    EasyIn,
    EasyOut,
    EasyOutEasyIn,
}
public enum RecoveryCases
{
    LevelUno,
    LevelDos,
    LevelTres,
}

public enum CooldownType
{
    Fast,
    Medium,
    Slow
}

public enum EnemyStates
{
    Idle,
    Born,
    FoundPlayer,
    CycleAround,
    TakeDamage,
    OnDeath
}