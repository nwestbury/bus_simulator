using UnityEngine;

namespace HeadsUp
{
    /// <summary>A seat from the seat map (spec §3.3). The transform is the sitter's hip point, facing forward.</summary>
    public class Seat : MonoBehaviour
    {
        public string id;
        public float floorY;            // the platform the seat stands on (wheel arches, rear deck)
        public Component occupant;      // Npc or RiderController

        public Npc reservedFor;         // an NPC who will board and sit here

        public bool Free => occupant == null && (reservedFor == null || reservedFor.Exited);
    }
}
