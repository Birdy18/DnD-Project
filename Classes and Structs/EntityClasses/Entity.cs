using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Classes.EntityClasses
{
    internal class Entity
    {
        public string? Name { get; set; }
        public int CurrentHitPoints { get; set; }
        public int MaxHitPoints { get; set; }
        public int ArmorClass { get; set; }
        public int Initiative { get; set; }
        public List<string>? Conditions { get; set; }
        public List<string>? Resistances { get; set; }
        public List<string>? Immunities { get; set; }
        public List<string>? Vulnerabilities { get; set; }
        public Abilities? Abilities { get; set; }
        public SavingThrows? SavingThrows { get; set; }
        public Senses? Senses { get; set; }
        public Characteristics? Characteristics { get; set; }
        public Entity() { }
    }

    internal class Player: Entity
    {
        public Class? PlayerClass { get; set; }
        public Race? PlayerRace { get; set; }
    }

    internal class Monster: Entity
    {
        public Type? MonsterType { get; set; }
        public Size? MonsterSize { get; set; }
    }

    public enum Race
    {
        Dwarf,
        Elf,
        Halfling,
        Human,
        Dragonborn,
        Gnome,
        HalfElf,
        HalfOrc,
        Tiefling
    }

    public enum Type
    {
        Aberration,
        Beast,
        Celestial,
        Construct,
        Dragon,
        Elemental,
        Fay,
        Fiend,
        Giant,
        Humanoid,
        Monstrositiy,
        Ooze,
        Plant,
        Undead
    }

    public enum Class
    {
        Barbarian,
        Bard,
        Cleric,
        Druid,
        Fighter,
        Monk,
        Paladin,
        Ranger,
        Rogue,
        Sorcerer,
        Warlock,
        Wizard
    }

    public enum Size
    {
        Tiny,
        Small,
        Medium,
        Large,
        Huge,
        Gargantuan
    }
}
