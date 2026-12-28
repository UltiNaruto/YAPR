using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class gml_Script_scr_Current_Room_Name
    {
        internal static string[] DependsOn()
        {
            return new string[0];
        }

        internal static void Apply(UndertaleData gmData)
        {
            CodeUtils.CreateFunction(
                gmData,
                "gml_Script_scr_Current_Room_Name",
                """
                var xx = argument0
                var yy = argument1

                if (room != rm_Zebeth)
                    return ""

                // Brinstar
                if (xx >= 1 && xx <= 4 && yy == 13)
                    return "Maru Mari Hall"
                if (xx == 5 && yy >= 13 && yy <= 17)
                    return "Early Construction"
                if (xx == 6 && yy == 17)
                    return "Kraid Prelude"
                if (xx >= 6 && xx <= 9 && yy == 13)
                    return "The Overhang"
                if (xx == 10 && yy >= 1 && yy <= 13)
                    return "Blue Tower"
                if (xx >= 7 && xx <= 9 && yy == 4)
                    return "Item Corridor (Long Beam)"
                if (xx == 6 && yy == 4)
                    return "Item Room (Long Beam)"
                if (xx == 11 && yy == 6)
                    return "Tower Bridge"
                if (xx == 12 && yy >= 1 && yy <= 10)
                    return "Orange Tower"
                if (xx >= 13 && xx <= 20 && yy == 10)
                    return "Orange Corridor"
                if (xx == 21 && yy == 10)
                    return "Norfair Prelude"
                if (xx >= 13 && xx <= 16 && yy == 6)
                    return "Blue Rocks West"
                if (xx == 17 && yy >= 6 && yy <= 8)
                    return "Blue Rock Connector West"
                if (xx >= 18 && xx <= 20 && yy == 6)
                    return "Blue Rocks Central"
                if (xx == 21 && yy >= 6 && yy <= 8)
                    return "Blue Rock Connector East"
                if (xx >= 19 && xx <= 20 && yy == 8)
                    return "Item Corridor (Ice Beam)"
                if (xx == 18 && yy == 8)
                    return "Item Room (Ice Beam)"
                if (xx >= 22 && xx <= 28 && yy == 6)
                    return "Blue Rocks East"
                if (xx == 29 && yy >= 2 && yy <= 6)
                    return "Orange Tower 2"
                if (xx >= 25 && xx <= 28 && yy == 4)
                    return "Item Corridor (Bombs)"
                if (xx == 24 && yy == 4)
                    return "Item Room (Bombs)"
                if (xx >= 20 && xx <= 28 && yy == 2)
                    return "Green Sanctuary E"
                if (xx == 19 && yy >= 1 && yy <= 2)
                    return "Green Hall"
                if (xx >= 15 && xx <= 18 && yy == 1)
                    return "Item Corridor (Varia)"
                if (xx == 14 && yy == 1)
                    return "Item Room (Varia)"
                if (xx >= 13 && xx <= 18 && yy == 2)
                    return "Green Sanctuary W"
                if (xx >= 4 && xx <= 9 && yy == 1)
                    return "Final Highway"
                if (xx == 3 && yy == 1)
                    return "Statue Chamber"
                if (xx == 2 && yy == 1)
                    return "Tourian Prelude"

                // Kraid
                if (xx == 6 && yy >= 19 && yy <= 23)
                    return "Kraid Entrance"
                if (xx >= 7 && xx <= 9 && yy == 20)
                    return "Upper Hall"
                if (xx == 10 && yy >= 16 && yy <= 20)
                    return "Apex Tower"
                if (xx >= 8 && xx <= 9 && yy == 16)
                    return "Upper Attic"
                if (xx >= 8 && xx <= 9 && yy == 17)
                    return "Central Attic"
                if (xx >= 8 && xx <= 9 && yy == 18)
                    return "Lower Attic"
                if (xx == 7 && yy >= 16 && yy <= 18)
                    return "Attic Access"
                if (xx >= 1 && xx <= 5 && yy == 20)
                    return "Arrival Chamber"
                if (xx == 0 && yy >= 20 && yy <= 26)
                    return "Bottomless Pond"
                if (xx >= 1 && xx <= 5 && yy == 21)
                    return "Pond Access"
                if (xx >= 7 && xx <= 9 && yy == 21)
                    return "Blue Closet"
                if (xx >= 4 && xx <= 5 && yy == 25)
                    return "Hall of Rejection"
                if (xx == 3 && yy >= 23 && yy <= 25)
                    return "Stairway of Hope"
                if (xx >= 4 && xx <= 5 && yy == 23)
                    return "Hall of Returns"
                if (xx >= 7 && xx <= 10 && yy == 23)
                    return "Acid Gauntlet"
                if (xx == 11 && yy >= 23 && yy <= 28)
                    return "Tower of Despair"
                if (xx >= 9 && xx <= 10 && yy == 24)
                    return "Acid Pier"
                if (xx >= 9 && xx <= 10 && yy == 28)
                    return "Waiting Room"
                if (xx == 8 && yy == 28)
                    return "Kraid Arena Access"
                if (xx == 7 && yy == 28)
                    return "Kraid Arena"
                if (xx == 8 && yy == 27)
                    return "Green Parlor"
                if (xx >= 3 && xx <= 7 && yy == 27)
                    return "Hall of Illusion"
                if (xx == 2 && yy >= 26 && yy <= 27)
                    return "Drain"
                if (xx == 1 && yy == 26)
                    return "Antechamber"
                if (xx >= 3 && xx <= 7 && yy == 26)
                    return "Back Storage"
                if (xx == 8 && yy >= 25 && yy <= 26)
                    return "Return Stairwell"
                if (xx == 7 && yy == 25)
                    return "Back Entrance"
                if (xx == 9 && yy == 26)
                    return "Upper Side Room Access"
                if (xx == 10 && yy >= 26 && yy <= 27)
                    return "East Stairwell"
                if (xx == 9 && yy == 27)
                    return "Lower Side Room Access"

                // Norfair
                if (xx == 21 && yy >= 12 && yy <= 13)
                    return "Norfair Entrance"
                if (xx >= 3 && xx <= 20 && yy == 13)
                    return "Bubble Wall"
                if (xx == 12 && yy >= 13 && yy <= 14)
                    return "Questionable Stairs"
                if (xx >= 13 && xx <= 16 && yy == 14)
                    return "Basalt Cache"
                if (xx >= 22 && xx <= 28 && yy == 13)
                    return "Ember Hall"
                if (xx == 29 && yy >= 9 && yy <= 20)
                    return "Bubble Tower"
                if (xx >= 24 && xx <= 28 && yy == 9)
                    return "Hidden Cache"
                if (xx >= 25 && xx <= 28 && yy == 10)
                    return "Weapons Cache"
                if (xx >= 26 && xx <= 28 && yy == 11)
                    return "Item Trial (Ice Beam)"
                if (xx >= 24 && xx <= 25 && yy == 11)
                    return "Item Room (Ice Beam)"
                if (xx == 23 && yy >= 9 && yy <= 11)
                    return "Cache Access"
                if (xx >= 18 && xx <= 28 && yy == 14)
                    return "Gauntlet"
                if (xx >= 27 && xx <= 28 && yy == 16)
                    return "Item Trial (High Jump)"
                if (xx >= 22 && xx <= 26 && yy == 16)
                    return "Item Room (High Jump)"
                if (xx == 21 && yy == 16)
                    return "Runway"
                if (xx >= 18 && xx <= 20 && yy == 16)
                    return "Lava Entryway"
                if (xx == 17 && yy >= 15 && yy <= 17)
                    return "Bubble Atrium"
                if (xx >= 15 && xx <= 16 && yy == 15)
                    return "Item Trial (Screw Attack)"
                if (xx == 14 && yy == 15)
                    return "Item Room (Screw Attack)"
                if (xx >= 18 && xx <= 27 && yy == 17)
                    return "Gumdrop Hall"
                if (xx == 28 && yy >= 17 && yy <= 18)
                    return "Lava Pier"
                if (xx >= 25 && xx <= 27 && yy == 18)
                    return "Fire Sea"
                if (xx >= 13 && xx <= 16 && yy == 16)
                    return "Upper Lava Highway"
                if (xx >= 13 && xx <= 16 && yy == 17)
                    return "Lower Lava Highway"
                if (xx == 12 && yy >= 16 && yy <= 19)
                    return "Highway Access"
                if (xx >= 13 && xx <= 15 && yy == 19)
                    return "Destroyed Highway"
                if (xx == 16 && yy >= 19 && yy <= 21)
                    return "Bubble Corridor West"
                if (xx >= 17 && xx <= 19 && yy == 21)
                    return "Bubble Cache"
                if (xx >= 17 && xx <= 19 && yy == 19)
                    return "Bubble Pillars"
                if (xx == 20 && yy >= 19 && yy <= 20)
                    return "Bubble Corridor East"
                if (xx >= 21 && xx <= 27 && yy == 19)
                    return "Path of Destruction"
                if (xx >= 18 && xx <= 19 && yy == 20)
                    return "Item Trial (Wave Beam)"
                if (xx == 17 && yy == 20)
                    return "Item Room (Wave Beam)"
                if (xx >= 24 && xx <= 28 && yy == 20)
                    return "Bubble Hall"
                if (xx == 23 && yy >= 20 && yy <= 21)
                    return "Purple Stairwell"
                if (xx == 24 && yy == 21)
                    return "Ridley Prelude"

                // Ridley
                if (xx == 24 && yy >= 23 && yy <= 24)
                    return "Ridley Entrance"
                if (xx == 23 && yy == 24)
                    return "Block Room E"
                if (xx == 22 && yy >= 23 && yy <= 24)
                    return "Block Room W"
                if (xx >= 17 && xx <= 21 && yy == 23)
                    return "Purple Gauntlet"
                if (xx >= 17 && xx <= 21 && yy == 24)
                    return "Hall of Pillars"
                if (xx == 16 && yy >= 24 && yy <= 26)
                    return "Artificial Passage"
                if (xx >= 14 && xx <= 15 && yy == 24)
                    return "Dessgeega Attic"
                if (xx >= 14 && xx <= 15 && yy == 26)
                    return "Path of Reflection"
                if (xx == 13 && yy >= 24 && yy <= 29)
                    return "Tower of Doom"
                if (xx >= 17 && xx <= 20 && yy == 26)
                    return "Green Bridge"
                if (xx == 21 && yy >= 26 && yy <= 28)
                    return "Gambit Tower"
                if (xx >= 22 && xx <= 23 && yy == 26)
                    return "Central Cache"
                if (xx >= 17 && xx <= 20 && yy == 28)
                    return "Ominous Hall"
                if (xx == 16 && yy == 28)
                    return "Ridley Arena"
                if (xx >= 14 && xx <= 15 && yy == 28)
                    return "Lava Reliquary"
                if (xx >= 22 && xx <= 28 && yy == 28)
                    return "Green Gauntlet"
                if (xx == 29 && yy >= 24 && yy <= 29)
                    return "Purple Tower"
                if (xx >= 25 && xx <= 28 && yy == 24)
                    return "Lava Foyer"
                if (xx >= 24 && xx <= 28 && yy == 26)
                    return "The Wall"
                if (xx >= 14 && xx <= 28 && yy == 29)
                    return "Infinite Gauntlet"

                // Tourian
                if (xx == 2 && yy >= 3 && yy <= 6)
                    return "Tourian Entrance"
                if (xx >= 3 && xx <= 8 && yy == 6)
                    return "Testing Chamber"
                if (xx == 9 && yy >= 6 && yy <= 10)
                    return "Rinka Tower"
                if (xx >= 4 && xx <= 8 && yy == 10)
                    return "Pipe Hall"
                if (xx >= 1 && xx <= 3 && yy == 10)
                    return "Command Center"
                if (xx == 0 && yy >= 2 && yy <= 10)
                    return "Escape Route"

                return "???"
                """
            );
        }
    }
}
