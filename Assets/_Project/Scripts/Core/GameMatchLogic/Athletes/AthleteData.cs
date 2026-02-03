using Sirenix.OdinInspector;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    [System.Serializable]
    public struct AthleteData
    {
        //TODO: Refactor, this should be serializable but also be a readonly property. Immutable types...
        [ShowInInspector] public int Id;
        [ShowInInspector] public string LastName;
        [ShowInInspector] public int Attack;
        [ShowInInspector] public float Defense;
        [ShowInInspector] public float Strength;
        [ShowInInspector] public float LowPass;
        [ShowInInspector] public float LongPass;
        [ShowInInspector] public float Reflexes;
        [ShowInInspector] public float Shooting;
        [ShowInInspector] public float Energy;
        [ShowInInspector] public float EnergyRecovery;
        [ShowInInspector] public AthleteRole Role;

        public AthleteData(AthleteData data)
        {
            Id = data.Id;
            LastName = data.LastName;
            Role = data.Role;
            Attack = data.Attack;
            Defense = data.Defense;
            Strength = data.Strength;
            LowPass = data.LowPass;
            LongPass = data.LongPass;
            Reflexes = data.Reflexes;
            Shooting = data.Shooting;
            Energy = data.Energy;
            EnergyRecovery = data.EnergyRecovery;
        }
        
        public AthleteData(int id, string lastName, AthleteRole role, int attack, float defense, float strength, float lowPass,float longPass, float reflexes, float shooting, float energy, float energyRecovery)
        {
            Id = id;
            LastName = lastName;
            Role = role;
            Attack = attack;
            Defense = defense;
            Strength = strength;
            LowPass = lowPass;
            LongPass = longPass;
            Reflexes = reflexes;
            Shooting = shooting;
            Energy = energy;
            EnergyRecovery = energyRecovery;
        }
    }
}