using F1Sim.Car;
using F1Sim.Race;
using UnityEngine;

namespace F1Sim.UI
{
    public sealed class RaceHud : MonoBehaviour
    {
        [SerializeField] private RaceManager race;
        [SerializeField] private CarController player;

        private void OnGUI()
        {
            if (player == null)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(16f, 16f, 340f, 240f), GUI.skin.box);
            GUILayout.Label($"<b>{player.DriverName}  #{player.CarNumber}</b>");
            GUILayout.Label($"Velocidad: {player.SpeedKph:0} km/h");
            GUILayout.Label($"Posición: {(race == null ? 1 : race.PlayerPosition)}   Vuelta: {(race == null ? 1 : race.CurrentLap)}/{(race == null ? 0 : race.TotalLaps)}");
            GUILayout.Label($"DRS: {(player.DrsActive ? "ACTIVO" : "OFF")}   ERS: {player.Ers.Charge01 * 100f:0}%");
            GUILayout.Label($"Neumático: {player.Tyres.CurrentCompound}   Desgaste: {player.Tyres.Wear * 100f:0}%");
            GUILayout.Label($"T° neumático: {player.Tyres.Temperature:0}°C   Agarre: {player.Tyres.GripMultiplier * 100f:0}%");
            GUILayout.Label($"Mejor vuelta: {FormatTime(race == null ? float.MaxValue : race.BestLapSeconds)}");
            GUILayout.EndArea();
        }

        private static string FormatTime(float seconds)
        {
            if (seconds > 3599f || seconds <= 0f)
            {
                return "--:--.---";
            }

            int minutes = Mathf.FloorToInt(seconds / 60f);
            float remaining = seconds - minutes * 60f;
            return $"{minutes:00}:{remaining:00.000}";
        }
    }
}
